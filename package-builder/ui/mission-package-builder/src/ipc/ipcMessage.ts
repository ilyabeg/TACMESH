import ipcStructure from '../../../../shared/ipc/ipc-structure.json';

// ipc message type & command types
export type IpcType = (typeof ipcStructure.type)[keyof typeof ipcStructure.type];
export type IpcCmnd = (typeof ipcStructure.command)[keyof typeof ipcStructure.command];

export interface IpcMessage {
    type: IpcType,
    command: IpcCmnd,
    // Record<Key, Value> = object of any key & value
    payload: Record<string, any> | null
}