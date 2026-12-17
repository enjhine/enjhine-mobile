import SwiftUI
import WebKit
import AVFoundation
import UIKit

final class NativeBridge: NSObject, WKScriptMessageHandler {
    private let synth = AVSpeechSynthesizer()

    func userContentController(_ controller: WKUserContentController, didReceive message: WKScriptMessage) {
        guard let body = message.body as? [String: Any],
              let action = body["action"] as? String else { return }
        switch action {
        case "share":
            let text = "\(body["title"] as? String ?? "") \(body["url"] as? String ?? "")"
            guard let root = UIApplication.shared.connectedScenes
                .compactMap({ ($0 as? UIWindowScene)?.keyWindow?.rootViewController }).first else { return }
            root.present(UIActivityViewController(activityItems: [text], applicationActivities: nil), animated: true)
        case "copy":
            UIPasteboard.general.string = body["text"] as? String
        case "speak":
            let u = AVSpeechUtterance(string: body["text"] as? String ?? "")
            u.voice = AVSpeechSynthesisVoice(language: body["lang"] as? String ?? "id-ID")
            synth.stopSpeaking(at: .immediate)
            synth.speak(u)
        case "stop":
            synth.stopSpeaking(at: .immediate)
        default:
            break
        }
    }
}

struct WebView: UIViewRepresentable {
    let bridge = NativeBridge()
    let url = URL(string: "https://enjhine.xyz/")!

    func makeUIView(context: Context) -> WKWebView {
        let config = WKWebViewConfiguration()
        config.allowsInlineMediaPlayback = true
        config.userContentController.add(bridge, name: "native")
        let web = WKWebView(frame: .zero, configuration: config)
        web.allowsBackForwardNavigationGestures = true
        web.load(URLRequest(url: url))
        return web
    }

    func updateUIView(_ uiView: WKWebView, context: Context) {}
}

struct ContentView: View {
    var body: some View {
        WebView().ignoresSafeArea()
    }
}

@main
struct EnjhineApp: App {
    var body: some Scene {
        WindowGroup {
            ContentView()
        }
    }
}
