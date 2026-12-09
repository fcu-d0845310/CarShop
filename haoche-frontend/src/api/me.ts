import http from './http'
import type { MeProfile, UpdateMeRequest } from '@/types'

export async function getMe(): Promise<MeProfile>{
    const res = await http.get<MeProfile>("/me");
    return res.data;
}
// 只能修改姓名、手機、地址
export async function updateMe(req: UpdateMeRequest): Promise<void> {
    await http.put("/me", req);
}
