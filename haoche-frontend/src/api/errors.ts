import axios from "axios";

export function getErrorMessage(error:unknown): string{
    if(!axios.isAxiosError(error)){//程式錯誤
        return "發生未預期的錯誤";
    }
    if(!error.response){
        return "無法連線到伺服器";
    }
    if(error.response.status === 429){
         const seconds = error.response.headers["retry-after"];
        return `嘗試次數過多，請 ${seconds ?? 60} 秒後再試`;
    }
      const title = error.response.data?.title;
      return typeof title === "string" ? title : "發生錯誤，請稍後再試";
}

// 400 驗證錯誤的欄位訊息，key 轉成前端欄位名稱（Email → email），每個欄位取第一則
export function getFieldErrors(error: unknown): Record<string, string> {
    const result: Record<string, string> = {};
    if (!axios.isAxiosError(error) || error.response?.status !== 400) return result;
    const errors = error.response.data?.errors;
    if (!errors || typeof errors !== "object") return result;
    for (const [key, messages] of Object.entries(errors)) {
        const field = key.charAt(0).toLowerCase() + key.slice(1);
        if (Array.isArray(messages) && typeof messages[0] === "string") result[field] = messages[0];
    }
    return result;
}