export function registerKeydown(binary) {
  const listener = (e) => {
    binary.invokeMethodAsync(
      "InputReceived",
      e.keyCode,
      e.shiftKey,
      e.altKey,
      e.ctrlKey
    );
  };

  document.addEventListener("keydown", listener, true);
  return { 
    dispose() { document.removeEventListener("keydown", listener, true); }
  };
}
