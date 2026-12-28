/** Snima preuzeti sadržaj kao fajl na računar korisnika. */
export function saveFile(content: Blob, fileName: string): void {
  const url = URL.createObjectURL(content);
  const link = document.createElement('a');
  link.href = url;
  link.download = fileName;
  link.click();

  // Bez ovoga fajl ostaje u memoriji dok je stranica otvorena.
  // Tek nakon klika, jer neki browseri prekinu preuzimanje ako se adresa odmah obriše.
  setTimeout(() => URL.revokeObjectURL(url));
}
