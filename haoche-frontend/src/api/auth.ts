import http from './http'
import type { LoginRequest, RegisterRequest, TokenResult } from '@/types'

export async function login(req: LoginRequest): Promise<TokenResult>{
    const res = await http.post<TokenResult>('auth/login',req);
    return res.data
}

export async function register(req: RegisterRequest): Promise<TokenResult>{
    const res = await http.post<TokenResult>('auth/register',req);
    return res.data
}