const listEl = document.getElementById("list");
const statusEl = document.getElementById("status");
const loadingEl = document.getElementById("loading");
const domainBarEl = document.getElementById("domainBar");

let currentTabId = null;

function setLoading(on) {
  loadingEl.classList.toggle("visible", on);
}

function setStatus(text, type = "info") {
  statusEl.textContent = text;
  statusEl.className = "status" + (type === "error" ? " error" : "");
}

function renderItems(items) {
  listEl.innerHTML = "";

  items.forEach((item) => {
    const card = document.createElement("button");
    card.className = "card";

    const icon = document.createElement("div");
    icon.className = "card-icon";
    icon.textContent = "🔑";

    const text = document.createElement("div");
    text.className = "card-text";

    const site = document.createElement("div");
    site.className = "card-site";
    site.textContent = item.siteName || "Без названия";

    const login = document.createElement("div");
    login.className = "card-login";
    login.textContent = item.login || "—";

    text.appendChild(site);
    text.appendChild(login);
    card.appendChild(icon);
    card.appendChild(text);

    card.addEventListener("click", () => fillItem(item));
    listEl.appendChild(card);
  });
}

function fillItem(item) {
  if (currentTabId == null) return;

  chrome.tabs.sendMessage(
    currentTabId,
    { type: "FILL", login: item.login, password: item.password },
    () => {
      if (chrome.runtime.lastError) {
        setStatus("Не удалось заполнить: " + chrome.runtime.lastError.message, "error");
        return;
      }
      window.close();
    }
  );
}

// === main ===
chrome.tabs.query({ active: true, currentWindow: true }, ([tab]) => {
  if (!tab || !tab.url) {
    setLoading(false);
    setStatus("Откройте обычный сайт (http/https)", "error");
    return;
  }

  let url;
  try {
    url = new URL(tab.url);
  } catch {
    setLoading(false);
    setStatus("Некорректный URL страницы", "error");
    return;
  }

  if (url.protocol !== "http:" && url.protocol !== "https:") {
    setLoading(false);
    setStatus("Автозаполнение работает только на http/https", "error");
    return;
  }

  currentTabId = tab.id;
  const domain = url.hostname;
  domainBarEl.textContent = domain;
  domainBarEl.style.display = "block";

  setLoading(true);
  setStatus("");

  chrome.runtime.sendMessage({ type: "GET_CREDENTIALS", domain }, (resp) => {
    setLoading(false);

    if (chrome.runtime.lastError) {
      setStatus(chrome.runtime.lastError.message, "error");
      return;
    }

    if (!resp) {
      setStatus("Нет ответа от Chipher", "error");
      return;
    }

    if (resp.error) {
      setStatus(resp.error, "error");
      return;
    }

    // Поддержка и старого формата {login, password}, и нового {items: [...]}
    const items = resp.items ?? (resp.login ? [resp] : []);

    if (items.length === 0) {
      setStatus("Для этого сайта нет сохранённых паролей", "info");
      return;
    }

    renderItems(items);
    setStatus(items.length === 1
      ? "Найдена 1 запись — нажмите, чтобы заполнить"
      : `Найдено ${items.length} записей — выберите нужную`);
  });
});
