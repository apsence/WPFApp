chrome.tabs.query({ active: true, currentWindow: true }, ([tab]) => {
  const domain = new URL(tab.url).hostname;

  chrome.runtime.sendMessage({ type: "GET_CREDENTIALS", domain }, (resp) => {
    if (resp?.login) {
      document.getElementById("fill").disabled = false;
      document.getElementById("fill").onclick = () => {
        chrome.tabs.sendMessage(tab.id, { type: "FILL", login: resp.login, password: resp.password });
        window.close();
      };
    } else {
      document.getElementById("status").textContent = resp?.error || "Не найдено";
    }
  });
});