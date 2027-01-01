"use strict";
// The frames, the tabs and the windows of the workspace pages.
document.addEventListener("DOMContentLoaded", () => {
  const body = document.body;
  const frame = body.dataset.frame;

  if (frame === "shell") {
    let known = null;
    window.addEventListener("message", event => {
      if (event.origin !== location.origin || event.source !== window.frames["content"]) return;
      if (known !== null && known !== event.data) window.frames["header"].location.reload();
      known = event.data;
    });
    return;
  }

  // A frame opened alone, for example from a bookmark, goes back to its place.
  if (window.top === window) {
    location.replace(body.dataset.shell);
    return;
  }
  // The header opens or closes the steps when the content changes.
  if (frame === "content") window.parent.postMessage(body.dataset.state, location.origin);

  document.querySelectorAll("form[data-confirm]").forEach(form =>
    form.addEventListener("submit", event => { if (!confirm(form.dataset.confirm)) event.preventDefault(); }));

  document.querySelectorAll('[role="tablist"]').forEach(list => {
    const tabs = [...list.querySelectorAll('[role="tab"]')];
    const select = tab => tabs.forEach(item => {
      const selected = item === tab;
      item.setAttribute("aria-selected", selected);
      item.tabIndex = selected ? 0 : -1;
      document.getElementById(item.getAttribute("aria-controls")).hidden = !selected;
    });
    tabs.forEach((tab, index) => {
      tab.addEventListener("click", () => select(tab));
      tab.addEventListener("keydown", event => {
        const target = { ArrowLeft: index - 1, ArrowRight: index + 1, Home: 0, End: tabs.length - 1 }[event.key];
        if (target === undefined) return;
        event.preventDefault();
        const next = tabs[(target + tabs.length) % tabs.length];
        select(next);
        next.focus();
      });
    });
    if (tabs.length) select(tabs.find(tab => tab.getAttribute("aria-selected") === "true") ?? tabs[0]);
  });

  document.querySelectorAll("[data-close]").forEach(button =>
    button.addEventListener("click", () => button.closest("dialog").close()));

  const fieldsOf = table =>
    [...document.querySelectorAll(`#panel-${table} input[name="fields"]`)].map(input => input.value);
  const fillFields = (select, table) =>
    select.replaceChildren(...fieldsOf(table).map(name => new Option(name, name)));

  document.querySelectorAll("[data-dialog]").forEach(button => button.addEventListener("click", () => {
    const panel = button.closest("[data-table]");
    const dialog = document.getElementById(button.dataset.dialog);
    const values = { ...panel?.dataset, ...button.dataset };
    dialog.querySelectorAll("[data-fill]").forEach(input => {
      input.value = values[input.dataset.fill] ?? "";
      // The table functions choose their field in a list of the same name.
      if ("fieldOnly" in input.dataset) input.disabled = values.field === undefined;
    });
    dialog.querySelectorAll("[data-text]").forEach(item => { item.textContent = values[item.dataset.text]; });
    dialog.querySelectorAll('[data-fields="own"]').forEach(select => fillFields(select, values.table));
    dialog.querySelectorAll("[data-other-table]").forEach(select => {
      const other = [...select.options].find(option => option.value !== values.table);
      if (other) select.value = other.value;
      select.dispatchEvent(new Event("change"));
    });
    dialog.querySelectorAll("[data-switch]").forEach(select => select.dispatchEvent(new Event("change")));
    dialog.dispatchEvent(new CustomEvent("prepare", { detail: { ...values, fields: panel ? fieldsOf(values.table) : [] } }));
    dialog.showModal();
  }));

  document.querySelectorAll("[data-other-table]").forEach(select => select.addEventListener("change", () =>
    fillFields(select.form.querySelector('[data-fields="other"]'), select.value)));

  // Shows only the settings of the chosen function; the hidden ones are not sent.
  document.querySelectorAll("[data-switch]").forEach(select => select.addEventListener("change", () =>
    select.form.querySelectorAll("[data-for]").forEach(item => {
      const used = item.dataset.for.split(" ").includes(select.value);
      item.hidden = !used;
      item.querySelectorAll("input, select").forEach(input => { input.disabled = !used; });
    })));
});
