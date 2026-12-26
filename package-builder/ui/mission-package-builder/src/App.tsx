import './styles/App.css'
import Header from './components/Header.tsx'
import PackageFields from './components/fields/PackageFields.tsx'
import PackageDetails from './components/details/PackageDetails.tsx'
import MainBody from './components/main-section/MainBody.tsx'
import { createContext, useContext, useEffect } from 'react'
import useMissionPackage, { type useMissionPkg } from './hooks/useMissionPackage.hook.ts'
import { sendMessage } from './ipc/ipcHandler.ts'
import type { MissionPackage } from './types/MissionPackage.ts'

// mission packag context to let child compoents edit
// the mission package object
//
export const MissionPkgContext = createContext<useMissionPkg | null>(null);

// small hook to use the pkg context anywhere with a null check
//
export const useMissionPkgContext = () => {
  const pkgContext = useContext(MissionPkgContext);

  if (!pkgContext)
    throw new Error('Package context was null');

  return pkgContext;
}

// sign and export mission package function
//
export async function signAndExportPkg(
  pkg: MissionPackage,
  updatePkg: <k extends keyof MissionPackage>(key: k, newValue: MissionPackage[k]) => void
) {

  // request to sign
  const signResponse = await sendMessage("signPkg", { ...pkg, });
  if (!signResponse) return;

  // sign response data
  //
  const resKey = signResponse["publicMissionKey"];
  const resSig = signResponse["missionPkgSignature"];

  // set the key and signature
  //
  updatePkg("publicKey", resKey);
  updatePkg("signature", resSig);

  // request to export the signed package
  //
  const signedPkg = { ...pkg, publicKey: resKey, signature: resSig };
  await sendMessage("exportPkg", signedPkg);
}

function App() {

  // get mission package state via mission package hook
  //
  const missionPkg = useMissionPackage();

  // request package version from the backend
  //
  useEffect(() => {
    // method to get package version on startup
    //
    async function getPkgVersion() {
      const response = await sendMessage("getPkgVersion", null);
      if (response) {
        // access response "version" field
        //
        missionPkg.updatePkg("version", response["version"]);
      }
    }
    getPkgVersion(); // execute method
  }, []);

  return (
    <div className="app-container">

      {/* provide mission package context to childs */}
      <MissionPkgContext value={missionPkg}>
        <Header />

        <div className='main-grid-container'>
          <PackageFields />
          <MainBody />
          <PackageDetails />
        </div>
      </MissionPkgContext>

    </div >
  )
}

export default App
