import {
  AfterViewInit,
  ChangeDetectionStrategy,
  Component,
  ElementRef,
  OnDestroy,
  ViewChild,
  inject,
  signal
} from '@angular/core';
import { FormsModule } from '@angular/forms';
import { Subscription } from 'rxjs';
import { ChatService } from '../services/chat.service';
import { DocumentInfo, DocumentService } from '../services/document.service';

type MessageRole = 'assistant' | 'user';

interface ChatMessage {
  id: string;
  role: MessageRole;
  text: string;
  time: string;
}

const SESSION_STORAGE_KEY = 'order-agent.sessionId';
const MESSAGES_STORAGE_KEY = 'order-agent.messages';

@Component({
  selector: 'app-chat',
  standalone: true,
  imports: [FormsModule],
  templateUrl: './chat.component.html',
  styleUrl: './chat.component.css',
  changeDetection: ChangeDetectionStrategy.OnPush
})
export class ChatComponent implements AfterViewInit, OnDestroy {
  private readonly chatService = inject(ChatService);
  private readonly documentService = inject(DocumentService);
  private requestSubscription?: Subscription;

  @ViewChild('messagesContainer')
  private messagesContainer?: ElementRef<HTMLDivElement>;

  readonly isSending = signal(false);
  readonly errorMessage = signal<string | null>(null);
  readonly messages = signal<ChatMessage[]>(this.loadMessages());
  readonly documents = signal<DocumentInfo[]>([]);
  readonly isUploading = signal(false);
  readonly documentError = signal<string | null>(null);

  draft = '';
  private sessionId: string | null = this.loadSessionId();

  readonly suggestions = [
    { icon: '⌕', title: 'محصولات موجود را نشان بده', message: 'چه محصولاتی در فروشگاه موجود است؟' },
    { icon: '▱', title: 'لپ‌تاپ‌ها را معرفی کن', message: 'لپ‌تاپ‌های موجود را با قیمت معرفی کن.' },
    { icon: '♧', title: 'پیگیری سفارش', message: 'می‌خواهم وضعیت سفارش شماره ۱۰۰۱ را پیگیری کنم.' }
  ];

  ngAfterViewInit(): void {
    this.scrollToBottom();
    this.loadDocuments();
  }

  ngOnDestroy(): void {
    this.requestSubscription?.unsubscribe();
  }

  get showSuggestions(): boolean {
    return this.messages().length === 1 && !this.isSending();
  }

  send(): void {
    const message = this.draft.trim();
    if (!message || this.isSending()) return;

    this.errorMessage.set(null);
    this.messages.update(current => [
      ...current,
      this.createMessage('user', message)
    ]);
    this.persistMessages();
    this.draft = '';
    this.isSending.set(true);
    this.scrollToBottom();

    this.requestSubscription = this.chatService.sendMessage({
      message,
      ...(this.sessionId ? { sessionId: this.sessionId } : {})
    }).subscribe({
      next: response => {
        this.sessionId = response.sessionId;
        this.saveSessionId(response.sessionId);
        this.messages.update(current => [
          ...current,
          this.createMessage('assistant', response.reply)
        ]);
        this.persistMessages();
        this.isSending.set(false);
        this.scrollToBottom();
      },
      error: error => {
        console.error('Chat API request failed.', error);
        this.isSending.set(false);
        this.errorMessage.set(this.getErrorMessage(error));
        this.scrollToBottom();
      }
    });
  }

  useSuggestion(message: string): void {
    if (this.isSending()) return;
    this.draft = message;
    this.send();
  }

  onComposerKeydown(event: KeyboardEvent): void {
    if (event.key === 'Enter' && !event.shiftKey) {
      event.preventDefault();
      this.send();
    }
  }

  startNewChat(): void {
    this.requestSubscription?.unsubscribe();
    this.isSending.set(false);
    this.errorMessage.set(null);
    this.draft = '';
    this.sessionId = null;
    this.clearSessionId();
    this.messages.set([this.welcomeMessage()]);
    this.persistMessages();
    this.scrollToBottom();
  }

  loadDocuments(): void {
    this.documentService.list().subscribe({
      next: documents => this.documents.set(documents),
      error: error => {
        console.error('Could not load knowledge base documents.', error);
        this.documentError.set('دریافت فهرست اسناد ناموفق بود.');
      }
    });
  }

  onFileSelected(event: Event): void {
    const input = event.target as HTMLInputElement;
    const file = input.files?.[0];
    if (file) {
      this.uploadDocument(file);
    }
    input.value = '';
  }

  uploadDocument(file: File): void {
    if (this.isUploading()) return;

    if (!file.name.toLowerCase().endsWith('.pdf')) {
      this.documentError.set('فقط فایل PDF مجاز است.');
      return;
    }

    this.documentError.set(null);
    this.isUploading.set(true);

    this.documentService.upload(file).subscribe({
      next: document => {
        this.documents.update(current => [document, ...current]);
        this.isUploading.set(false);
      },
      error: error => {
        console.error('Could not upload the document.', error);
        this.documentError.set(
          error?.error?.error ?? 'بارگذاری سند ناموفق بود. لطفاً دوباره تلاش کن.'
        );
        this.isUploading.set(false);
      }
    });
  }

  removeDocument(id: string): void {
    this.documentService.remove(id).subscribe({
      next: () => {
        this.documents.update(current =>
          current.filter(document => document.id !== id)
        );
      },
      error: error => {
        console.error('Could not delete the document.', error);
        this.documentError.set('حذف سند ناموفق بود.');
      }
    });
  }

  private createMessage(role: MessageRole, text: string): ChatMessage {
    return {
      id: this.createId(),
      role,
      text,
      time: new Intl.DateTimeFormat('fa-IR', {
        hour: '2-digit',
        minute: '2-digit'
      }).format(new Date())
    };
  }

  private welcomeMessage(): ChatMessage {
    return this.createMessage(
      'assistant',
      'سلام! خوش اومدی 👋\nمن دستیار هوشمند فروشگاهم. می‌تونم برای پیدا کردن محصولات، اطلاع از قیمت و موجودی و پیگیری سفارش‌ها کمکت کنم.\n\nاز کجا شروع کنیم؟'
    );
  }

  private loadMessages(): ChatMessage[] {
    if (typeof sessionStorage === 'undefined') return [this.fallbackWelcome()];

    try {
      const saved = sessionStorage.getItem(MESSAGES_STORAGE_KEY);
      if (!saved) return [this.fallbackWelcome()];
      const parsed = JSON.parse(saved) as ChatMessage[];
      return Array.isArray(parsed) && parsed.length > 0
        ? parsed
        : [this.fallbackWelcome()];
    } catch {
      return [this.fallbackWelcome()];
    }
  }

  private fallbackWelcome(): ChatMessage {
    return {
      id: 'welcome',
      role: 'assistant',
      text: 'سلام! خوش اومدی 👋\nمن دستیار هوشمند فروشگاهم. می‌تونم برای پیدا کردن محصولات، اطلاع از قیمت و موجودی و پیگیری سفارش‌ها کمکت کنم.\n\nاز کجا شروع کنیم؟',
      time: ''
    };
  }

  private persistMessages(): void {
    if (typeof sessionStorage === 'undefined') return;
    try {
      sessionStorage.setItem(MESSAGES_STORAGE_KEY, JSON.stringify(this.messages()));
    } catch (error) {
      console.warn('Could not persist chat messages.', error);
    }
  }

  private loadSessionId(): string | null {
    if (typeof sessionStorage === 'undefined') return null;
    return sessionStorage.getItem(SESSION_STORAGE_KEY);
  }

  private saveSessionId(value: string): void {
    if (typeof sessionStorage !== 'undefined') {
      sessionStorage.setItem(SESSION_STORAGE_KEY, value);
    }
  }

  private clearSessionId(): void {
    if (typeof sessionStorage !== 'undefined') {
      sessionStorage.removeItem(SESSION_STORAGE_KEY);
    }
  }

  private scrollToBottom(): void {
    requestAnimationFrame(() => {
      const element = this.messagesContainer?.nativeElement;
      if (element) element.scrollTo({ top: element.scrollHeight, behavior: 'smooth' });
    });
  }

  private createId(): string {
    return typeof crypto !== 'undefined' && 'randomUUID' in crypto
      ? crypto.randomUUID()
      : `${Date.now()}-${Math.random().toString(16).slice(2)}`;
  }

  private getErrorMessage(error: { status?: number }): string {
    if (error.status === 0) {
      return 'ارتباط با سرور برقرار نشد. مطمئن شو API در حال اجراست و آدرس Proxy درست تنظیم شده است.';
    }
    if (error.status === 404) {
      return 'مسیر /api/chat در سرور پیدا نشد. آدرس و Endpoint بک‌اند را بررسی کن.';
    }
    return 'در ارسال پیام مشکلی پیش آمد. لطفاً دوباره تلاش کن.';
  }
}
