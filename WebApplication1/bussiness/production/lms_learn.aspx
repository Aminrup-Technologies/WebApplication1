<%@ Page Title="e-LMS Topic" Language="C#" MasterPageFile="~/bussiness/production/webmaster.Master" AutoEventWireup="true" CodeBehind="lms_learn.aspx.cs" Inherits="WebApplication1.bussiness.production.lms_learn" %>

<asp:Content ID="Content1" ContentPlaceHolderID="head" runat="server">
    <link href="css/lms.css" rel="stylesheet" />
</asp:Content>
<asp:Content ID="Content2" ContentPlaceHolderID="ContentPlaceHolder1" runat="server">
    <%
    /* When: 2026-12-01 | Why: Correct adjudicated eLMS P1 security and progress-integrity defects | What: Encode learner-facing question text and derive progress mode from persisted topic/player configuration instead of trusting client input. */
    %>
    <div class="right_col lms-page" role="main">
        <div class="page-title modern-page-header"><div class="title_left"><h3>e-LMS</h3></div></div>
        <div class="clearfix"></div>
        <p><a href="lms_home.aspx">e-LMS</a></p>
        <asp:Label ID="lblMsg" runat="server"></asp:Label>
        <asp:Panel ID="pnlMain" runat="server" Visible="false">
            <div class="x_panel modern-panel">
                <div class="x_title modern-title"><h2><asp:Label ID="lblHeading" runat="server"></asp:Label></h2><div class="clearfix"></div></div>
                <div class="x_content">
                    <p><asp:Label ID="lblType" runat="server"></asp:Label></p>
                    <div class="lms-player" id="lmsPlayer">
                        <div id="lmsStage" runat="server" class="lms-stage">
                            <asp:Literal ID="litPlayer" runat="server"></asp:Literal>
                        </div>
                        <div class="lms-controls" id="lmsControls">
                            <button type="button" id="lmsPlay">Play</button>
                            <input type="range" id="lmsSeek" min="0" max="1000" value="0" aria-label="Position" />
                            <span class="lms-time" id="lmsTime">0:00 / 0:00</span>
                            <button type="button" id="lmsMute">Mute</button>
                            <input type="range" id="lmsVolume" class="lms-volume" min="0" max="100" value="100" aria-label="Volume" />
                            <button type="button" id="lmsFull">Full screen</button>
                        </div>
                    </div>
                    <div class="progress lms-milestone">
                        <div id="lmsBar" runat="server" class="progress-bar" role="progressbar" style="width:0%;min-width:2em;">0%</div>
                    </div>
                    <p><asp:Label ID="lblMilestone" runat="server"></asp:Label></p>
                    <asp:HyperLink ID="lnkCertificate" runat="server" Visible="false" CssClass="btn btn-success btn-sm" Text="Download certificate"></asp:HyperLink>
                    <asp:Panel ID="pnlQuiz" runat="server" Visible="false" CssClass="lms-quiz">
                        <asp:Label ID="lblPass" runat="server"></asp:Label>
                        <asp:Repeater ID="rptQuestions" runat="server" OnItemDataBound="rptQuestions_ItemDataBound">
                            <ItemTemplate>
                                <div class="form-group">
                                    <asp:HiddenField ID="hidQuestionId" runat="server" Value='<%# Eval("Id") %>' />
                                    <strong><%#: Eval("QuestionText") %></strong>
                                    <asp:RadioButtonList ID="rblOptions" runat="server"></asp:RadioButtonList>
                                    <asp:CheckBoxList ID="cblOptions" runat="server" Visible="false"></asp:CheckBoxList>
                                </div>
                            </ItemTemplate>
                        </asp:Repeater>
                        <asp:Button ID="btnSubmit" runat="server" Text="Submit quiz" CssClass="btn btn-success btn-sm" OnClick="btnSubmit_Click" />
                    </asp:Panel>
                    <%-- When: 2026-12-02 | Why: Bind LMS state-changing requests to the authenticated session to mitigate CSRF. | What: Added session-bound ViewState protection and a cryptographically random session token for progress requests without changing LMS business behavior. --%>
                    <script>
                        (function () {
                            var stage = document.getElementById('<%= lmsStage.ClientID %>');
                            var bar = document.getElementById('<%= lmsBar.ClientID %>');
                            var controls = document.getElementById('lmsControls');
                            var playBtn = document.getElementById('lmsPlay');
                            var seek = document.getElementById('lmsSeek');
                            var timeLabel = document.getElementById('lmsTime');
                            var muteBtn = document.getElementById('lmsMute');
                            var volume = document.getElementById('lmsVolume');
                            var fullBtn = document.getElementById('lmsFull');
                            var shell = document.getElementById('lmsPlayer');
                            if (!stage) return;
                            var topic = stage.getAttribute('data-topic');
                            var kind = stage.getAttribute('data-kind');
                            var progressToken = '<%= System.Web.HttpUtility.JavaScriptStringEncode(ProgressRequestToken) %>';
                            var high = parseInt(stage.getAttribute('data-progress') || '0', 10);
                            var done = stage.getAttribute('data-complete') === '1';
                            var media = kind === 'video' || kind === 'youtube';
                            var posting = false;
                            var lastPost = 0;
                            var dragging = false;
                            if (!media) controls.style.display = 'none';
                            function paint(value) {
                                if (value < 0) value = 0;
                                if (value > 100) value = 100;
                                bar.style.width = value + '%';
                                bar.textContent = value + '%';
                                bar.setAttribute('aria-valuenow', value);
                            }
                            function clock(seconds) {
                                seconds = Math.max(0, Math.floor(seconds || 0));
                                var m = Math.floor(seconds / 60);
                                var s = seconds % 60;
                                return m + ':' + (s < 10 ? '0' : '') + s;
                            }
                            function limit() { return done ? 100 : high; }
                            function send(progress) {
                                if (done) return;
                                var now = Date.now();
                                if (posting || now - lastPost < 2000) return;
                                posting = true;
                                lastPost = now;
                                var body = 'topic=' + encodeURIComponent(topic) + '&mode=' + encodeURIComponent(kind) + '&progress=' + encodeURIComponent(progress) + '&token=' + encodeURIComponent(progressToken);
                                var request = new XMLHttpRequest();
                                request.open('POST', 'lms_progress.ashx', true);
                                request.setRequestHeader('Content-Type', 'application/x-www-form-urlencoded');
                                request.onreadystatechange = function () {
                                    if (request.readyState !== 4) return;
                                    posting = false;
                                    if (request.status !== 200) return;
                                    var payload = JSON.parse(request.responseText);
                                    if (typeof payload.progress === 'number') paint(payload.progress);
                                    if (payload.complete) window.location.reload();
                                };
                                request.send(body);
                            }
                            function showTime(current, duration) {
                                timeLabel.textContent = clock(current) + ' / ' + clock(duration);
                                if (!dragging && duration > 0) seek.value = Math.floor(current / duration * 1000);
                            }
                            paint(high);
                            fullBtn.addEventListener('click', function () {
                                if (!document.fullscreenElement) shell.requestFullscreen();
                                else document.exitFullscreen();
                            });
                            if (kind === 'youtube') {
                                var videoId = stage.getAttribute('data-video');
                                window.onYouTubeIframeAPIReady = function () {
                                    var player = new YT.Player('lmsYt', {
                                        videoId: videoId,
                                        width: Math.max(stage.clientWidth, 320),
                                        height: 480,
                                        playerVars: { rel: 0, controls: 1, modestbranding: 1 },
                                        events: { onReady: watch, onStateChange: watch }
                                    });
                                    function watch() {
                                        if (!player.getDuration) return;
                                        var duration = player.getDuration();
                                        if (!(duration > 0)) return;
                                        var pct = Math.floor(player.getCurrentTime() / duration * 100);
                                        if (!done && pct > high + 1) {
                                            player.seekTo(high / 100 * duration, true);
                                            return;
                                        }
                                        if (pct > high) high = pct;
                                        paint(done ? Math.max(high, pct) : high);
                                        showTime(player.getCurrentTime(), duration);
                                        playBtn.textContent = player.getPlayerState() === 1 ? 'Pause' : 'Play';
                                        send(high);
                                    }
                                    window.setInterval(watch, 500);
                                    playBtn.addEventListener('click', function () {
                                        if (player.getPlayerState && player.getPlayerState() === 1) player.pauseVideo();
                                        else player.playVideo();
                                    });
                                    muteBtn.addEventListener('click', function () {
                                        if (player.isMuted()) { player.unMute(); muteBtn.textContent = 'Mute'; }
                                        else { player.mute(); muteBtn.textContent = 'Unmute'; }
                                    });
                                    volume.addEventListener('input', function () {
                                        player.setVolume(parseInt(volume.value, 10));
                                        if (parseInt(volume.value, 10) === 0) player.mute();
                                        else player.unMute();
                                    });
                                    seek.addEventListener('input', function () {
                                        dragging = true;
                                        var duration = player.getDuration();
                                        if (!(duration > 0)) return;
                                        var pct = Math.min(seek.value / 10, limit());
                                        seek.value = Math.floor(pct * 10);
                                        player.seekTo(pct / 100 * duration, true);
                                    });
                                    seek.addEventListener('change', function () { dragging = false; });
                                };
                                var tag = document.createElement('script');
                                tag.src = 'https://www.youtube.com/iframe_api';
                                document.body.appendChild(tag);
                                return;
                            }
                            if (kind === 'video') {
                                var video = document.getElementById('lmsVideo');
                                if (!video) return;
                                video.addEventListener('loadedmetadata', function () {
                                    if (video.duration > 0 && high > 0 && high < 100) video.currentTime = high / 100 * video.duration;
                                });
                                video.addEventListener('seeking', function () {
                                    if (!(video.duration > 0) || done) return;
                                    var pct = video.currentTime / video.duration * 100;
                                    if (pct > high + 1) video.currentTime = high / 100 * video.duration;
                                });
                                video.addEventListener('timeupdate', function () {
                                    if (!(video.duration > 0)) return;
                                    var pct = Math.floor(video.currentTime / video.duration * 100);
                                    if (pct > high) high = pct;
                                    paint(high);
                                    showTime(video.currentTime, video.duration);
                                    send(high);
                                });
                                video.addEventListener('play', function () { playBtn.textContent = 'Pause'; });
                                video.addEventListener('pause', function () { playBtn.textContent = 'Play'; });
                                playBtn.addEventListener('click', function () {
                                    if (video.paused) video.play(); else video.pause();
                                });
                                muteBtn.addEventListener('click', function () {
                                    video.muted = !video.muted;
                                    muteBtn.textContent = video.muted ? 'Unmute' : 'Mute';
                                });
                                volume.addEventListener('input', function () {
                                    video.volume = parseInt(volume.value, 10) / 100;
                                    video.muted = video.volume === 0;
                                });
                                seek.addEventListener('input', function () {
                                    dragging = true;
                                    if (!(video.duration > 0)) return;
                                    var pct = Math.min(seek.value / 10, limit());
                                    seek.value = Math.floor(pct * 10);
                                    video.currentTime = pct / 100 * video.duration;
                                });
                                seek.addEventListener('change', function () { dragging = false; });
                                return;
                            }
                            if (done) return;
                            window.setInterval(function () {
                                if (document.visibilityState !== 'visible') return;
                                send(high);
                            }, 5000);
                        })();
                    </script>
                </div>
            </div>
        </asp:Panel>
    </div>
</asp:Content>
