const HOST_NAME = "com.chipher.autofill";

chrome.runtime.onMessage.addListener((msg, sender, sendResponse) => {
    if (msg.type === "GET_CREDENTIALS") {
    chrome.runtime.sendNativeMessage(
      HOST_NAME,
      { action: "get", domain: new URL(sender.tab.url).hostname },
      (response) => {
        if (chrome.runtime.lastError) {
          console.error("Native host error:", chrome.runtime.lastError.message);
          return;
        }
        sendResponse(response);
      }
    );
    return true;
  }
})