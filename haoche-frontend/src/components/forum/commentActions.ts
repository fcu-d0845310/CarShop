import type { InjectionKey, Ref } from 'vue'

// PostDetailView provide、各層 CommentItem inject 的留言操作
export interface CommentActions {
  editingId: Ref<number | null>     // 正在編輯的留言 id
  replyingId: Ref<number | null>    // 正在回覆的留言 id
  startReply: (commentId: number) => void
  startEdit: (commentId: number) => void
  cancel: () => void
  reply: (parentId: number, content: string) => Promise<void>
  save: (commentId: number, content: string) => Promise<void>
  remove: (commentId: number) => void   // 開啟刪除確認對話框
}

export const commentActionsKey: InjectionKey<CommentActions> = Symbol('commentActions')
