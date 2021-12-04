const blockBottom = {
  id: "R-A-1399059-21",
  renderTo: "rtb-banner",
  size: {
    w: 1000,
    h: 120,
  },
  get width() {
    return this.size.w
  },
  get height() {
    return this.size.h
  },
  updateElementSize() {
    document.documentElement.style.setProperty("--banner-width", this.width + "px")
    document.documentElement.style.setProperty("--banner-height", this.height + "px")
  }
}

function URefresh(id, render){
  (function(w, d, n, s, t) {
    w[n] = w[n] || [];
    w[n].push(function() {
      Ya.Context.AdvManager.render({
        blockId: id,
        renderTo: render,
        async: true
      });
    });
    t = d.getElementsByTagName("script")[0];
    s = d.createElement("script");
    s.type = "text/javascript";
    s.src = "//an.yandex.ru/system/context.js";
    s.async = true;
    t.parentNode.insertBefore(s, t);
  })(this, this.document,"yandexContextAsyncCallbacks");
}

function LoadAds() {
  console.log(`[${blockBottom.id}] updated at: ${new Date().toTimeString()}`)
  blockBottom.updateElementSize()
  URefresh(blockBottom.id, blockBottom.renderTo)
}

function resize() {
  const h = window.innerHeight
  const w = window.innerWidth

  const yandexOffset = {
    x: 400,
    y: 50
  }

  const desiredSize = {
    aspect: 16 / 9,
    get height() {
      return h - blockBottom.height - yandexOffset.y
    },
    get width() {
      return this.height * this.aspect
    }
  }
  const container = document.querySelector("#unityContainer")
  container.style.height = desiredSize.height + "px"
  // container.style.width = Math.max(blockBottom.width, w - yandexOffset.x) + "px"
  container.style.width = Math.max(blockBottom.width, desiredSize.width) + "px"
}

window.addEventListener("resize", (event) => {
  /* 
  a = w / h
  w = h * a
  h = w / a
  */
  resize()
})

resize()

LoadAds();

setInterval(LoadAds, 30 * 1000);
