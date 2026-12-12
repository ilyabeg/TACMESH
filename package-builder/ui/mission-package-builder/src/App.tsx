import './styles/App.css'
import Header from './components/Header.tsx'
import PackageFields from './components/fields/PackageFields.tsx'

function App() {
  return (
    <div className="app-container">
      <Header />

      <div className='main-grid-container'>
        <PackageFields />
      </div>
    </div>
  )
}

export default App
