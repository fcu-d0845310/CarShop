import http from './http'
import type { CompleteProfileRequest, GoogleCallbackRequest, LoginRequest, RegisterRequest, TokenResult } from '@/types'

export async function login(req: LoginRequest): Promise<TokenResult>{
    const res = await http.post<TokenResult>('auth/login',req);
    return res.data
}

export async function register(req: RegisterRequest): Promise<TokenResult>{
    const res = await http.post<TokenResult>('auth/register',req);
    return res.data
}

// 取得 Google 登入網址（後端產生 state、nonce、PKCE）
export async function getGoogleAuthorizeUrl(): Promise<string>{
    const res = await http.get<{ url: string }>('auth/google/authorize-url');
    return res.data.url
}

// 用 Google 導回的 code、state 完成登入
export async function googleCallback(req: GoogleCallbackRequest): Promise<TokenResult>{
    const res = await http.post<TokenResult>('auth/google/callback',req);
    return res.data
}

// Google 會員補填資料，回傳新的 token
export async function completeProfile(req: CompleteProfileRequest): Promise<TokenResult>{
    const res = await http.post<TokenResult>('auth/complete-profile',req);
    return res.data
}
