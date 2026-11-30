export function applyLocalization(localization) {
  document.documentElement.lang = localization.language;
  document.title = localization.brand;
  document.querySelector('meta[name="description"]').content = localization.welcomeCopy;
  document.querySelector(".brand").setAttribute("aria-label", localization.brandHome);

  for (const element of document.querySelectorAll("[data-i18n]")) {
    element.textContent = localization[element.dataset.i18n];
  }
  for (const element of document.querySelectorAll("[data-i18n-placeholder]")) {
    element.placeholder = localization[element.dataset.i18nPlaceholder];
  }
  for (const element of document.querySelectorAll("[data-i18n-aria-label]")) {
    element.setAttribute("aria-label", localization[element.dataset.i18nAriaLabel]);
  }
}
