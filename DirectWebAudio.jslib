mergeInto(LibraryManager.library, {
DirectAudio_Preload: function(urlPtr) {
        var url = UTF8ToString(urlPtr);
        if (!window._directAudio)
        {
            window._directAudio = {
            ctx: new(window.AudioContext || window.webkitAudioContext)(),
        buffers: { },
        loading: { }
            }
            ;
        }
        var store = window._directAudio;
        if (store.ctx.state === "suspended")
        {
            store.ctx.resume();
        }
        if (!store.buffers[url] && !store.loading[url])
        {
            store.loading[url] = fetch(url)
              .then(function(r) { return r.arrayBuffer(); })
        .then(function(data) { return store.ctx.decodeAudioData(data); })
        .then(function(buf) { store.buffers[url] = buf; })
        .catch(function(err) { console.error("DirectAudio error:", url, err); });
        }
    },

  DirectAudio_Play: function(urlPtr, volume) {
        var url = UTF8ToString(urlPtr);
        if (!window._directAudio)
        {
            window._directAudio = {
            ctx: new(window.AudioContext || window.webkitAudioContext)(),
        buffers: { },
        loading: { }
            }
            ;
        }
        var store = window._directAudio;
        if (store.ctx.state === "suspended")
        {
            store.ctx.resume();
        }
        if (store.buffers[url])
        {
            var src = store.ctx.createBufferSource();
            var gain = store.ctx.createGain();
            gain.gain.value = volume;
            src.buffer = store.buffers[url];
            src.connect(gain);
            gain.connect(store.ctx.destination);
            src.start(0);
            return;
        }
        if (!store.loading[url])
        {
            store.loading[url] = fetch(url)
              .then(function(r) { return r.arrayBuffer(); })
        .then(function(data) { return store.ctx.decodeAudioData(data); })
        .then(function(buf) { store.buffers[url] = buf; })
        .catch(function(err) { console.error("DirectAudio error:", url, err); });
        }
    }
});