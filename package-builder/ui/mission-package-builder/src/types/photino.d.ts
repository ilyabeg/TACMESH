
// adding photino ipc methods definitions to External interface
// globally to ensure ts lets use them at write time.
// Photino automatically injects these methods at runtime.
//
declare global {
    interface External {
        sendMessage(message: string): void;
        receiveMessage(callback: (message: string) => void): void;
    }
}