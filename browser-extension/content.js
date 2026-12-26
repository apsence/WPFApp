(() => {
  // Guard: если content.js уже загружен на этой странице — не регистрируем второй listener
  if (window.__chipherContentScriptLoaded) return;
  window.__chipherContentScriptLoaded = true;
  
  function findLoginFields(){
      const password = document.querySelector('input[type="password"]');
      const username = document.querySelector('input[type="email"], input[name*="login"], input[autocomplete="username"]');
  
      return { password, username };
  }
  
  function setNativeValue(el, value) {
    const setter = Object.getOwnPropertyDescriptor(
      el instanceof HTMLTextAreaElement ? HTMLTextAreaElement.prototype : HTMLInputElement.prototype,
      "value"
    ).set;
    setter.call(el, value);
    el.dispatchEvent(new Event("input", { bubbles: true }));
    el.dispatchEvent(new Event("change", { bubbles: true }));
  }

  chrome.runtime.onMessage.addListener((msg, sender, sendResponse) => {
    if (msg?.type === "FILL") {
      try {
        const { password, username } = findLoginFields();
        if (username) setNativeValue(username, msg.login);
        if (password) setNativeValue(password, msg.password);
        sendResponse({ ok: true });
      } catch (e) {
        sendResponse({ ok: false, error: e.message });
      }
    }
    return false;   // listener синхронный — порт можно закрывать
  });
})();
