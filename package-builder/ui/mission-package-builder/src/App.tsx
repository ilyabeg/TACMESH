import './styles/App.css'
import Header from './components/Header.tsx'
import PackageFields from './components/fields/PackageFields.tsx'
import PackageDetails from './components/details/PackageDetails.tsx'
import MainBody from './components/main-section/MainBody.tsx'

function App() {
  return (
    <div className="app-container">

      <Header />

      <div className='main-grid-container'>
        <PackageFields />
        <MainBody />
        <PackageDetails />
      </div>

    </div>
  )
}

export default App
