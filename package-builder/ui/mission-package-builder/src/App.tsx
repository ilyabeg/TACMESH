import './styles/App.css'
import Header from './components/Header.tsx'
import PackageFields from './components/fields/PackageFields.tsx'
import PackageDetails from './components/details/PackageDetails.tsx'
import MainBody from './components/main-section/MainBody.tsx'
import { createContext, useState } from 'react'
import type { MissionPackage } from '../types/MissionPackage.ts'
import { DefaultPackage } from '../types/MissionPackage.ts'

// mission package context type definition
//
export interface PkgContext {
  pkg: MissionPackage,
  updatePkg: <k extends keyof MissionPackage>(key: k, newField: MissionPackage[k]) => void
}

// mission packag context to let child compoents edit
// the mission package object
//
export const MissionPkgContext = createContext<PkgContext | null>(null);

function App() {

  // mission package state
  //
  const [missionPkg, setMissionPkg] = useState<MissionPackage>(DefaultPackage);

  // helper to update the mission package through the child components
  //
  function updatePackage<k extends keyof MissionPackage>(key: k, newValue: MissionPackage[k]) {
    setMissionPkg(previousFileds => ({ ...previousFileds, [key]: newValue }));
  }

  return (
    <div className="app-container">

      <Header />

      <div className='main-grid-container'>

        <MissionPkgContext value={{ pkg: missionPkg, updatePkg: updatePackage }}>

          <PackageFields />
          <MainBody />
          <PackageDetails />

        </MissionPkgContext>

      </div>

    </div>
  )
}

export default App
