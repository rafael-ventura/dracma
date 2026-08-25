import { Navigate, Route, Routes } from 'react-router-dom'
import { LoginPage } from './auth/LoginPage'
import { ProtectedRoute } from './auth/ProtectedRoute'
import { AuctionDetailPage } from './features/market/AuctionDetailPage'
import { AuctionListPage } from './features/market/AuctionListPage'
import { AppLayout } from './layout/AppLayout'

function App() {
  return (
    <Routes>
      <Route path="/login" element={<LoginPage />} />

      <Route
        path="/"
        element={
          <ProtectedRoute>
            <AppLayout />
          </ProtectedRoute>
        }
      >
        <Route index element={<Navigate to="leiloes" replace />} />
        <Route path="leiloes" element={<AuctionListPage />} />
        <Route path="leiloes/:auctionId" element={<AuctionDetailPage />} />
      </Route>

      <Route path="*" element={<Navigate to="/" replace />} />
    </Routes>
  )
}

export default App
