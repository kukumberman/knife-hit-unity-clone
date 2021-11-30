function OnUnityProgress(unityInstance, progress) {
  if (!unityInstance.Module) {
    console.log("No module");
    return;
  }

  const container = document.querySelector("#progress-container");
  const fill = document.querySelector("#progress-container > .progress > .fill");

  fill.style.width = `${progress * 100}%`;

  if (progress === 1) {
    container.style.display = "none";
  }

  console.log(`Unity Progess: ${progress}`);
}
