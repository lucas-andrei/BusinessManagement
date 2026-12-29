// ============================================================
//  Pizzeria front-end demo — vanilla JS, no build step.
//  Consumes PizzeriaAPI (ASP.NET) over HTTP.
// ============================================================

// ---- API base: overridable + persisted ----
const DEFAULT_API = "http://localhost:5191";
let API_BASE = localStorage.getItem("pizzeria.apiBase") || DEFAULT_API;

const api = (path) => `${API_BASE}/api${path}`;

/** fetch + JSON helper with uniform error extraction. */
async function request(path, options = {}) {
  const res = await fetch(api(path), {
    headers: { "Content-Type": "application/json" },
    ...options,
  });

  const text = await res.text();
  let data = null;
  if (text) {
    try { data = JSON.parse(text); } catch { data = text; }
  }

  if (!res.ok) {
    const msg = (data && data.message) || (typeof data === "string" && data) ||
      `Eroare ${res.status}`;
    throw new Error(msg);
  }
  return data;
}

// ---- tiny DOM helpers ----
const $ = (sel, root = document) => root.querySelector(sel);
const $$ = (sel, root = document) => [...root.querySelectorAll(sel)];
const lei = (n) => `${Number(n).toFixed(2)} lei`;

function toast(message, type = "info") {
  const el = document.createElement("div");
  el.className = `toast ${type}`;
  el.textContent = message;
  $("#toasts").appendChild(el);
  setTimeout(() => {
    el.style.opacity = "0";
    el.style.transition = "opacity 0.3s";
    setTimeout(() => el.remove(), 300);
  }, 3500);
}

// ============================================================
//  Navigation (tabs)
// ============================================================
$$("#tabs .tab").forEach((btn) => {
  btn.addEventListener("click", () => {
    $$("#tabs .tab").forEach((b) => b.classList.remove("active"));
    $$(".view").forEach((v) => v.classList.remove("active"));
    btn.classList.add("active");
    $(`#view-${btn.dataset.view}`).classList.add("active");
  });
});

// ============================================================
//  API status indicator
// ============================================================
async function pingApi() {
  const status = $("#apiStatus");
  try {
    await request("/Menus/food");
    status.className = "api-status ok";
    status.querySelector(".label").textContent = "API conectat";
  } catch {
    status.className = "api-status down";
    status.querySelector(".label").textContent = "API indisponibil";
  }
}

// ============================================================
//  ORDERS view: menu + cart
// ============================================================
const cart = new Map(); // productId -> { id, name, price, type, qty }

function renderSkeletons(container, n = 4) {
  container.innerHTML = Array.from({ length: n })
    .map(() => `<div class="skeleton"></div>`).join("");
}

async function loadMenus() {
  const foodEl = $("#foodMenu");
  const bevEl = $("#beverageMenu");
  renderSkeletons(foodEl);
  renderSkeletons(bevEl);

  try {
    const [food, beverages] = await Promise.all([
      request("/Menus/food"),
      request("/Menus/beverages"),
    ]);
    renderMenu(foodEl, food, "Food");
    renderMenu(bevEl, beverages, "Beverage");
  } catch (err) {
    foodEl.innerHTML = `<p class="empty">Nu pot încărca meniul: ${err.message}</p>`;
    bevEl.innerHTML = "";
  }
}

function renderMenu(container, items, type) {
  if (!items || items.length === 0) {
    container.innerHTML = `<p class="empty">Niciun produs. Adaugă din tab-ul Inventar.</p>`;
    return;
  }
  container.innerHTML = "";
  items.forEach((item) => {
    const card = document.createElement("div");
    card.className = "card";
    card.innerHTML = `
      <div class="name">${escapeHtml(item.name)}</div>
      <div class="price">${lei(item.price)}</div>
      <button>Adaugă</button>`;
    card.querySelector("button").addEventListener("click", () =>
      addToCart({ ...item, type }));
    container.appendChild(card);
  });
}

function addToCart(item) {
  const existing = cart.get(item.id);
  if (existing) existing.qty += 1;
  else cart.set(item.id, { ...item, qty: 1 });
  renderCart();
}

function changeQty(id, delta) {
  const item = cart.get(id);
  if (!item) return;
  item.qty += delta;
  if (item.qty <= 0) cart.delete(id);
  renderCart();
}

function renderCart() {
  const box = $("#cartItems");
  const placeBtn = $("#placeOrder");

  if (cart.size === 0) {
    box.innerHTML = `<p class="empty">Coșul este gol. Adaugă produse din meniu.</p>`;
    $("#cartTotal").textContent = lei(0);
    placeBtn.disabled = true;
    return;
  }

  box.innerHTML = "";
  let total = 0;
  cart.forEach((item) => {
    total += item.price * item.qty;
    const row = document.createElement("div");
    row.className = "cart-item";
    row.innerHTML = `
      <span class="ci-name">${escapeHtml(item.name)}</span>
      <div class="qty">
        <button data-act="dec">−</button>
        <span>${item.qty}</span>
        <button data-act="inc">+</button>
      </div>
      <span class="ci-price">${lei(item.price * item.qty)}</span>
      <button class="ci-remove" title="Elimină">✕</button>`;
    row.querySelector('[data-act="dec"]').onclick = () => changeQty(item.id, -1);
    row.querySelector('[data-act="inc"]').onclick = () => changeQty(item.id, +1);
    row.querySelector(".ci-remove").onclick = () => { cart.delete(item.id); renderCart(); };
    box.appendChild(row);
  });

  $("#cartTotal").textContent = lei(total);
  placeBtn.disabled = false;
}

async function placeOrder() {
  const payload = [...cart.values()].map((i) => ({
    productId: i.id,
    quantity: i.qty,
  }));

  const btn = $("#placeOrder");
  btn.disabled = true;
  btn.textContent = "Se trimite…";

  try {
    const order = await request("/Orders", {
      method: "POST",
      body: JSON.stringify(payload),
    });
    const n = order.items ? order.items.length : payload.length;
    $("#orderResult").innerHTML =
      `<p style="color:var(--green)">✔ Comandă creată (${n} produse) · total ${lei(order.totalPrice ?? 0)}</p>
       <p style="color:var(--muted);font-size:12px">ID: ${order.id ?? "—"}</p>`;
    toast("Comandă plasată cu succes", "success");
    cart.clear();
    renderCart();
    loadMenus(); // refresh in case stock ran out
  } catch (err) {
    $("#orderResult").innerHTML = `<p style="color:var(--red)">✘ ${escapeHtml(err.message)}</p>`;
    toast(err.message, "error");
  } finally {
    btn.textContent = "Trimite comanda";
    btn.disabled = cart.size === 0;
  }
}

$("#placeOrder").addEventListener("click", placeOrder);
$("#reloadMenu").addEventListener("click", loadMenus);

// ============================================================
//  INVENTORY view: create ingredient / beverage / food + stock
// ============================================================

// ---- ingredient ----
$("#formIngredient").addEventListener("submit", async (e) => {
  e.preventDefault();
  const f = e.target;
  try {
    const created = await request("/Inventory/ingredients", {
      method: "POST",
      body: JSON.stringify({
        name: f.name.value.trim(),
        initialQuantity: Number(f.initialQuantity.value),
      }),
    });
    toast(`Ingredient creat: ${created.name} (ID ${shortId(created.id)})`, "success");
    f.reset();
  } catch (err) {
    toast(err.message, "error");
  }
});

// ---- beverage ----
$("#formBeverage").addEventListener("submit", async (e) => {
  e.preventDefault();
  const f = e.target;
  try {
    const created = await request("/Inventory/beverages", {
      method: "POST",
      body: JSON.stringify({
        name: f.name.value.trim(),
        price: Number(f.price.value),
        initialQuantity: Number(f.initialQuantity.value),
      }),
    });
    toast(`Băutură creată: ${created.name} (ID ${shortId(created.id)})`, "success");
    f.reset();
    loadMenus();
  } catch (err) {
    toast(err.message, "error");
  }
});

// ---- food item with recipe rows ----
function addRecipeRow() {
  const row = document.createElement("div");
  row.className = "recipe-row";
  row.innerHTML = `
    <input placeholder="nume ingredient" class="r-name" />
    <input type="number" min="1" value="1" class="r-qty" />
    <button type="button" title="șterge">✕</button>`;
  row.querySelector("button").onclick = () => row.remove();
  $("#recipeRows").appendChild(row);
}
$("#addRecipeRow").addEventListener("click", addRecipeRow);
addRecipeRow(); // start with one row

$("#formFood").addEventListener("submit", async (e) => {
  e.preventDefault();
  const f = e.target;
  const ingredients = $$("#recipeRows .recipe-row")
    .map((r) => ({
      ingredientName: r.querySelector(".r-name").value.trim(),
      quantity: Number(r.querySelector(".r-qty").value),
    }))
    .filter((i) => i.ingredientName);

  try {
    const created = await request("/Inventory/food", {
      method: "POST",
      body: JSON.stringify({
        name: f.name.value.trim(),
        price: Number(f.price.value),
        ingredients,
      }),
    });
    toast(`Produs creat: ${created.name} (ID ${shortId(created.id)})`, "success");
    f.reset();
    $("#recipeRows").innerHTML = "";
    addRecipeRow();
    loadMenus();
  } catch (err) {
    toast(err.message, "error");
  }
});

// ---- stock check / add ----
$("#checkStock").addEventListener("click", async () => {
  const type = $("#stockType").value;
  const id = $("#stockId").value.trim();
  if (!id) return toast("Introdu un ID", "error");
  try {
    const stock = await request(`/Inventory/${type}/${id}`);
    $("#stockResult").innerHTML =
      `<span style="color:var(--green)">Stoc curent: <strong>${stock ?? "necunoscut"}</strong></span>`;
  } catch (err) {
    $("#stockResult").innerHTML = `<span style="color:var(--red)">${escapeHtml(err.message)}</span>`;
  }
});

$("#addStock").addEventListener("click", async () => {
  const type = $("#stockType").value;
  const id = $("#stockId").value.trim();
  const amount = Number($("#stockAmount").value);
  if (!id) return toast("Introdu un ID", "error");
  try {
    await request(`/Inventory/${type}/${id}`, {
      method: "POST",
      body: JSON.stringify({ quantity: amount }),
    });
    toast(`Stoc adăugat: +${amount}`, "success");
    $("#checkStock").click();
  } catch (err) {
    toast(err.message, "error");
  }
});

// ============================================================
//  API base editor
// ============================================================
function refreshApiLabel() { $("#apiBaseLabel").textContent = API_BASE; }
$("#editApiBase").addEventListener("click", (e) => {
  e.preventDefault();
  const val = prompt("Adresa API (base URL):", API_BASE);
  if (val) {
    API_BASE = val.replace(/\/$/, "");
    localStorage.setItem("pizzeria.apiBase", API_BASE);
    refreshApiLabel();
    pingApi();
    loadMenus();
  }
});

// ---- utils ----
function escapeHtml(s) {
  return String(s ?? "").replace(/[&<>"']/g, (c) =>
    ({ "&": "&amp;", "<": "&lt;", ">": "&gt;", '"': "&quot;", "'": "&#39;" }[c]));
}
function shortId(id) { return id ? String(id).slice(0, 8) : "—"; }

// ============================================================
//  Boot
// ============================================================
refreshApiLabel();
renderCart();
pingApi();
loadMenus();
