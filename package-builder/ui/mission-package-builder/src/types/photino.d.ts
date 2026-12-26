
// adding photino ipc methods definitions to External
// interface to ensure ts lets use them at write time.
// Photino automatically injects these methods at runtime.
//
interface External {
    sendMessage(message: string): void;
    receiveMessage(callback: (message: string) => void): void;
}
