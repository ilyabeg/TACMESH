import './styles/App.css'
import Header from './components/Header.tsx'
import PackageFields from './components/fields/PackageFields.tsx'
import PackageDetails from './components/details/PackageDetails.tsx'
import MainBody from './components/main-section/MainBody.tsx'
import { createContext, useContext } from 'react'
import useMissionPackage, { type useMissionPkg } from './hooks/useMissionPackage.hook.ts'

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

function App() {

  // get mission package state via mission package hook
  //
  const missionPkg = useMissionPackage();

  return (
    <div className="app-container">

      <Header />

      <div className='main-grid-container'>

        {/* provide mission package context to childs */}
        <MissionPkgContext value={missionPkg}>

          <PackageFields />
          <MainBody />
          <PackageDetails />

        </MissionPkgContext>

      </div>

    </div>
  )
}

export default App
