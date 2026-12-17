Enjhine Mobile - Android (Kotlin/WebView), iOS (SwiftUI/WKWebView), Unity (C#).
Web harus memanggil bridge:
  Android : AndroidBridge.share(url, title) / copy(text) / speak(text, lang) / stop()
  iOS     : window.webkit.messageHandlers.native.postMessage({action:"share",url,title})
            (juga action copy/speak/stop dengan field text/lang)
