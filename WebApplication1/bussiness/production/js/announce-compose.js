(function () {
    function byId(id) { return document.getElementById(id); }

    function editor() { return byId('announceEditor'); }

    function hidBody() {
        return byId(window.announceComposeIds && window.announceComposeIds.body);
    }

    function hidQuestions() {
        return byId(window.announceComposeIds && window.announceComposeIds.questions);
    }

    function hidImageSrc() {
        return byId(window.announceComposeIds && window.announceComposeIds.imageSrc);
    }

    function hidImageAction() {
        return byId(window.announceComposeIds && window.announceComposeIds.imageAction);
    }

    var savedRange = null;

    function escapeHtml(text) {
        return String(text || '')
            .replace(/&/g, '&amp;')
            .replace(/</g, '&lt;')
            .replace(/>/g, '&gt;')
            .replace(/"/g, '&quot;');
    }

    window.announceSync = function () {
        var ed = editor();
        var hid = hidBody();
        if (!ed || !hid) return;
        var clone = ed.cloneNode(true);
        var selected = clone.querySelectorAll('.announce-img-selected');
        for (var i = 0; i < selected.length; i++) {
            selected[i].className = (selected[i].className || '').replace(/\bannounce-img-selected\b/g, '').replace(/\s+/g, ' ').trim();
        }
        hid.value = clone.innerHTML;
        window.announceSurveySync();
    };

    window.announceCmd = function (cmd) {
        var ed = editor();
        if (ed) ed.focus();
        document.execCommand(cmd, false, null);
        window.announceSync();
    };

    window.announceSaveRange = function () {
        var ed = editor();
        var sel = window.getSelection();
        if (!ed || !sel || sel.rangeCount === 0) return;
        var range = sel.getRangeAt(0);
        if (!ed.contains(range.commonAncestorContainer)) return;
        savedRange = range.cloneRange();
    };

    function restoreSavedRange() {
        var ed = editor();
        if (!ed || !savedRange) return null;
        ed.focus();
        var sel = window.getSelection();
        sel.removeAllRanges();
        sel.addRange(savedRange);
        return savedRange;
    }

    window.announceFontSize = function (px) {
        var ed = editor();
        if (!ed || !px) return;
        var sel = window.getSelection();
        var range = null;
        if (sel && sel.rangeCount > 0 && !sel.getRangeAt(0).collapsed && ed.contains(sel.getRangeAt(0).commonAncestorContainer)) {
            range = sel.getRangeAt(0);
        } else {
            range = restoreSavedRange();
            sel = window.getSelection();
        }
        if (!range || range.collapsed || !ed.contains(range.commonAncestorContainer)) return;
        var span = document.createElement('span');
        span.style.fontSize = px;
        try {
            range.surroundContents(span);
        } catch (ex) {
            var frag = range.extractContents();
            span.appendChild(frag);
            range.insertNode(span);
        }
        sel.removeAllRanges();
        var next = document.createRange();
        next.selectNodeContents(span);
        sel.addRange(next);
        savedRange = next.cloneRange();
        window.announceSync();
    };

    function clearImageSelection() {
        var ed = editor();
        if (!ed) return;
        var imgs = ed.querySelectorAll('img.announce-img-selected');
        for (var i = 0; i < imgs.length; i++) imgs[i].className = (imgs[i].className || '').replace(/\bannounce-img-selected\b/g, '').trim();
        var hid = hidImageSrc();
        if (hid) hid.value = '';
        refreshImageList();
    }

    function selectImage(img) {
        clearImageSelection();
        if (!img) return;
        img.className = ((img.className || '') + ' announce-img-selected').trim();
        var hid = hidImageSrc();
        if (hid) hid.value = img.getAttribute('src') || '';
        refreshImageList();
    }

    function refreshImageList() {
        var host = byId('announceImageList');
        var ed = editor();
        if (!host || !ed) return;
        var imgs = ed.getElementsByTagName('img');
        if (imgs.length === 0) {
            host.innerHTML = '<p class="announce-help">No images in this message yet.</p>';
            return;
        }
        var html = '';
        var selectedSrc = hidImageSrc() ? hidImageSrc().value : '';
        for (var i = 0; i < imgs.length; i++) {
            var src = imgs[i].getAttribute('src') || '';
            var active = src === selectedSrc ? ' is-selected' : '';
            html += '<button type="button" class="announce-image-thumb' + active + '" data-src="' + escapeHtml(src) + '">';
            html += '<img src="' + escapeHtml(src) + '" alt="" /></button>';
        }
        host.innerHTML = html;
        var thumbs = host.querySelectorAll('.announce-image-thumb');
        for (var t = 0; t < thumbs.length; t++) {
            thumbs[t].onclick = function () {
                var src = this.getAttribute('data-src');
                var edNow = editor();
                var found = edNow ? edNow.querySelector('img[src="' + src.replace(/"/g, '') + '"]') : null;
                selectImage(found);
            };
        }
    }

    window.announceDeleteImage = function () {
        var src = hidImageSrc() ? hidImageSrc().value : '';
        var ed = editor();
        if (!ed || !src) return false;
        var img = ed.querySelector('img[src="' + src.replace(/"/g, '') + '"]');
        if (!img) return false;
        var parent = img.parentNode;
        parent.removeChild(img);
        if (parent && parent.tagName === 'P' && parent.innerHTML.replace(/\s|&nbsp;/g, '') === '') {
            parent.parentNode.removeChild(parent);
        }
        clearImageSelection();
        window.announceSync();
        return false;
    };

    window.announcePrepareReplace = function () {
        var src = hidImageSrc() ? hidImageSrc().value : '';
        var action = hidImageAction();
        if (!src) {
            if (action) action.value = '';
            return true;
        }
        if (action) action.value = 'replace';
        window.announceSync();
        return true;
    };

    window.announcePrepareUpload = function () {
        var action = hidImageAction();
        if (action) action.value = 'insert';
        window.announceSync();
        return true;
    };

    function surveyRows() {
        return document.querySelectorAll('#announceSurveyList .announce-q-card');
    }

    function optionBlock(type) {
        return type === 'Single' || type === 'Multi';
    }

    function cardHtml(item, index) {
        var type = item.type || 'TextLine';
        var options = (item.options || []).join('\n');
        var showOpts = optionBlock(type) ? '' : ' style="display:none;"';
        return '<div class="announce-q-card" data-index="' + index + '">'
            + '<div class="announce-q-head"><strong>Question ' + (index + 1) + '</strong>'
            + '<button type="button" class="btn announce-btn announce-btn-danger btn-xs" onclick="announceSurveyRemove(' + index + ')">Remove</button></div>'
            + '<div class="row">'
            + '<div class="col-md-4 form-group"><label>Type</label>'
            + '<select class="form-control announce-q-type" onchange="announceSurveyTypeChanged(this)">'
            + option('TextLine', 'Text (single line)', type)
            + option('Multiline', 'Multiline', type)
            + option('Single', 'MCQ (one answer)', type)
            + option('Multi', 'Multi choice', type)
            + option('YesNo', 'Yes / No', type)
            + '</select></div>'
            + '<div class="col-md-8 form-group"><label>Question</label>'
            + '<input type="text" class="form-control announce-q-text" maxlength="500" value="' + escapeHtml(item.text || '') + '" /></div>'
            + '</div>'
            + '<div class="form-group announce-q-options"' + showOpts + '><label>Options <small>one per line</small></label>'
            + '<textarea class="form-control announce-q-opts" rows="3">' + escapeHtml(options) + '</textarea></div>'
            + '</div>';
    }

    function option(value, label, selected) {
        return '<option value="' + value + '"' + (selected === value ? ' selected="selected"' : '') + '>' + label + '</option>';
    }

    function parseStoredQuestions(text) {
        var list = [];
        if (!text) return list;
        var lines = String(text).replace(/\r\n/g, '\n').split('\n');
        for (var i = 0; i < lines.length; i++) {
            var line = lines[i].trim();
            if (!line) continue;
            var parts = line.split('|');
            var item = { type: 'TextLine', text: '', options: [] };
            if (parts.length === 1) {
                item.text = parts[0];
            } else {
                item.type = normalizeType(parts[0]);
                item.text = parts[1] || '';
                if (parts.length > 2 && parts[2]) {
                    var opts = parts[2].split(';');
                    for (var o = 0; o < opts.length; o++) {
                        if (opts[o].trim()) item.options.push(opts[o].trim());
                    }
                }
            }
            list.push(item);
        }
        return list;
    }

    function normalizeType(type) {
        var t = String(type || '').trim();
        if (/^mcq$/i.test(t) || /^single$/i.test(t)) return 'Single';
        if (/^multi$/i.test(t)) return 'Multi';
        if (/^yesno$/i.test(t)) return 'YesNo';
        if (/^multiline$/i.test(t) || /^text$/i.test(t)) return 'Multiline';
        if (/^textline$/i.test(t)) return 'TextLine';
        return 'TextLine';
    }

    function collectQuestions() {
        var cards = surveyRows();
        var list = [];
        for (var i = 0; i < cards.length; i++) {
            var typeEl = cards[i].querySelector('.announce-q-type');
            var textEl = cards[i].querySelector('.announce-q-text');
            var optsEl = cards[i].querySelector('.announce-q-opts');
            var type = typeEl ? typeEl.value : 'TextLine';
            var text = textEl ? textEl.value.replace(/\|/g, ' ').trim() : '';
            var options = [];
            if (optionBlock(type) && optsEl) {
                var raw = optsEl.value.replace(/\r\n/g, '\n').split('\n');
                for (var o = 0; o < raw.length; o++) {
                    var bit = raw[o].replace(/[|;]/g, ' ').trim();
                    if (bit) options.push(bit);
                }
            }
            list.push({ type: type, text: text, options: options });
        }
        return list;
    }

    window.announceSurveySync = function () {
        var hid = hidQuestions();
        if (!hid) return;
        var list = collectQuestions();
        var lines = [];
        for (var i = 0; i < list.length; i++) {
            if (!list[i].text) continue;
            var line = list[i].type + '|' + list[i].text;
            if (list[i].options.length) line += '|' + list[i].options.join(';');
            lines.push(line);
        }
        hid.value = lines.join('\n');
    };

    function renderSurvey(list) {
        var host = byId('announceSurveyList');
        if (!host) return;
        if (!list.length) list = [{ type: 'TextLine', text: '', options: [] }];
        var html = '';
        for (var i = 0; i < list.length; i++) html += cardHtml(list[i], i);
        host.innerHTML = html;
        window.announceSurveySync();
    }

    window.announceSurveyAdd = function () {
        var list = collectQuestions();
        list.push({ type: 'TextLine', text: '', options: [] });
        renderSurvey(list);
        return false;
    };

    window.announceSurveyRemove = function (index) {
        var list = collectQuestions();
        if (index >= 0 && index < list.length) list.splice(index, 1);
        renderSurvey(list);
        return false;
    };

    window.announceSurveyTypeChanged = function (sel) {
        var card = sel;
        while (card && !(card.className && card.className.indexOf('announce-q-card') >= 0)) card = card.parentNode;
        if (!card) return;
        var opts = card.querySelector('.announce-q-options');
        if (opts) opts.style.display = optionBlock(sel.value) ? '' : 'none';
        window.announceSurveySync();
    };

    window.announceToggleSurvey = function () {
        var type = byId(window.announceComposeIds && window.announceComposeIds.type);
        var panel = byId('announceSurveyPanel');
        if (!panel) return;
        var isSurvey = type && type.value === 'Survey';
        panel.style.display = isSurvey ? '' : 'none';
    };

    function pickerIcons() {
        return {
            time: 'fa fa-clock-o',
            date: 'fa fa-calendar',
            up: 'fa fa-chevron-up',
            down: 'fa fa-chevron-down',
            previous: 'fa fa-chevron-left',
            next: 'fa fa-chevron-right',
            today: 'fa fa-crosshairs',
            clear: 'fa fa-trash',
            close: 'fa fa-times'
        };
    }

    function initPickers() {
        if (!window.jQuery || !jQuery.fn.datetimepicker) return;
        var ids = [
            window.announceComposeIds && window.announceComposeIds.start,
            window.announceComposeIds && window.announceComposeIds.close
        ];
        for (var i = 0; i < ids.length; i++) {
            if (!ids[i]) continue;
            jQuery('#' + ids[i]).datetimepicker({
                format: 'YYYY-MM-DD HH:mm',
                sideBySide: false,
                collapse: false,
                useCurrent: false,
                showClear: true,
                showTodayButton: true,
                showClose: true,
                allowInputToggle: true,
                widgetPositioning: { horizontal: 'auto', vertical: 'bottom' },
                icons: pickerIcons()
            }).on('click', function () {
                var picker = jQuery(this).data('DateTimePicker');
                if (picker) picker.show();
            });
        }
    }

    function loadPicker(done) {
        if (window.jQuery && jQuery.fn.datetimepicker) {
            done();
            return;
        }
        var s = document.createElement('script');
        s.src = '../vendors/bootstrap-datetimepicker/build/js/bootstrap-datetimepicker.min.js';
        s.onload = done;
        document.body.appendChild(s);
    }

    window.announceComposeInit = function () {
        var ed = editor();
        var hid = hidBody();
        if (ed && hid) ed.innerHTML = hid.value || '';
        if (ed) {
            ed.onclick = function (e) {
                var t = e.target || e.srcElement;
                if (t && t.tagName === 'IMG') selectImage(t);
            };
            ed.onkeyup = function () { window.announceSaveRange(); window.announceSync(); };
            ed.onmouseup = function () { window.announceSaveRange(); window.announceSync(); };
        }
        refreshImageList();
        renderSurvey(parseStoredQuestions(hidQuestions() ? hidQuestions().value : ''));
        window.announceToggleSurvey();
        var type = byId(window.announceComposeIds && window.announceComposeIds.type);
        if (type) type.onchange = window.announceToggleSurvey;
        if (window.addEventListener) {
            window.addEventListener('load', function () { loadPicker(initPickers); });
        } else {
            window.attachEvent('onload', function () { loadPicker(initPickers); });
        }
    };
})();
