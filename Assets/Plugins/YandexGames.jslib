mergeInto(LibraryManager.library, {
  ShowFullscreenAdv: function () {
    console.log(".jslib ShowFullscreenAdv");
    showFullscreenAdv();
  },
  ShowRewardedAdv: function(id) {
    console.log(".jslib ShowRewardedAdv");
    id = Pointer_stringify(id);
    showRewardedAdv(id);
  }
});
