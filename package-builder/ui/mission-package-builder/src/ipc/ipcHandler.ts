import type { IpcCmnd, IpcMessage } from "./ipcMessage";

// map to enable an await for sending messages
// and returning the response payload
//
const pendingCommands = new Map<IpcCmnd, (responsePayload: Record<string, any> | null) => void>();

// connect the window IPC receive handler 
//
window.external?.receiveMessage?.(message => {
    // deserialize the response
    const response: IpcMessage = JSON.parse(message);
    const command: IpcCmnd = response.command;

    // get the matching resolve function for the 
    // original sendMessage() call
    //
    const resolve = pendingCommands.get(command);
    if (resolve) {
        // resolve the response value and delete
        // the pending command because it's handled
        //
        pendingCommands.delete(command);
        resolve(response.payload);
    }
});

// wrapper function to send IPC messages 
// to the backend across the ui
//
export function sendMessage(
    command: IpcCmnd,
    payload: Record<string, any> | null
): Promise<Record<string, any> | null> {

    // return if the command has already been sent 
    // and is awaiting an answer (or window.external
    // has not been populated yet by photino)
    //
    if (pendingCommands.has(command) || !window.external?.sendMessage)
        return Promise.resolve(null);

    // build the request
    //
    const request: IpcMessage = {
        type: "request",
        command: command,
        payload: payload
    }
    // serialize into json and send over to backend
    //
    const message: string = JSON.stringify(request);

    // promise a response value for this function call
    //
    return new Promise<Record<string, any> | null>(resolve => {

        // NOTE: resolve is a function created by JavaScript, 
        // wired specifically to this Promise object

        // map this command call to the resolve function
        //
        pendingCommands.set(command, resolve);
        window.external.sendMessage(message);
    })
}

