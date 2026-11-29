const pageContent = document.querySelector("#page-content");

export async function loadView(viewName) {
  const response = await fetch(new URL(`../views/${viewName}.html`, import.meta.url));
  if (!response.ok) {
    throw new Error(`Could not load view "${viewName}" (${response.status}).`);
  }

  pageContent.innerHTML = await response.text();
}
