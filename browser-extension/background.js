const HOST_NAME = "com.chipher.autofill";

chrome.runtime.onMessage.addListener((msg, sender, sendResponse) => {
  if (msg?.type !== "GET_CREDENTIALS") return false;

  if (!msg.domain) {
    sendResponse({ error: "no domain" });
    return false;
  }

  chrome.runtime.sendNativeMessage(
    HOST_NAME,
    { action: "get", domain: msg.domain },
    (response) => {
      if (chrome.runtime.lastError) {
        sendResponse({ error: chrome.runtime.lastError.message });
        return;
      }
      sendResponse(response);
    }
  );

  return true;
});
