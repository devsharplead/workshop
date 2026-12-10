import { HttpClient } from '@angular/common/http';
import { Injectable, inject } from '@angular/core';
import { Observable } from 'rxjs';

export interface DocumentInfo {
  id: string;
  fileName: string;
  chunkCount: number;
  uploadedAt: string;
}

@Injectable({ providedIn: 'root' })
export class DocumentService {
  private readonly http = inject(HttpClient);

  list(): Observable<DocumentInfo[]> {
    return this.http.get<DocumentInfo[]>('/api/documents');
  }

  upload(file: File): Observable<DocumentInfo> {
    const form = new FormData();
    form.append('file', file);
    return this.http.post<DocumentInfo>('/api/documents/upload', form);
  }

  remove(id: string): Observable<void> {
    return this.http.delete<void>(`/api/documents/${id}`);
  }
}
