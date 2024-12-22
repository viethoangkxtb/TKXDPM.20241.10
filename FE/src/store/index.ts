// src/store/index.ts
import { configureStore } from '@reduxjs/toolkit'
import cartReducer from './cartSlice'
import productReducer from './productSlice'
import authReducer from './authSlice'
import mediaReducer from './mediaSlice'
import orderReducer from './orderSlice'
import adminReducer from './adminSlice'
export const store = configureStore({
  reducer: {
    cart: cartReducer,
    products: productReducer,
    media: mediaReducer,
    auth: authReducer,
    orders: orderReducer , // Thêm dòng này
    admin : adminReducer
  }
})
export type RootState = ReturnType<typeof store.getState>
export type AppDispatch = typeof store.dispatch