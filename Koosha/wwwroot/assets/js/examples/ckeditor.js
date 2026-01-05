'use strict';
$(document).ready(function () {

    if($('#editor-demo1').length) {
        CKEDITOR.replace('editor-demo1');
    }

    if($('#editor-demo2').length) {
        CKEDITOR.replace('editor-demo2', {
            // Define the toolbar groups as it is a more accessible solution.
            toolbarGroups: [
                { "name": "document", "groups": ["mode", "document", "doctools"] },
                { "name": "clipboard", "groups": ["clipboard", "undo"] },
                { "name": "editing", "groups": ["find", "selection", "spellchecker"] },
                { "name": "forms", "groups": ["forms"] },
                { "name": "basicstyles", "groups": ["basicstyles", "cleanup"] },
                { "name": "paragraph", "groups": ["list", "indent", "blocks", "align", "bidi"] },
                { "name": "links", "groups": ["links"] },
                { "name": "insert", "groups": ["insert"] },
                { "name": "styles", "groups": ["styles"] },  // اینجا اضافه شد
                { "name": "colors", "groups": ["colors"] },
                { "name": "tools", "groups": ["tools"] },
                { "name": "others", "groups": ["others"] },
                { "name": "about", "groups": ["about"] }
            ],
            removeButtons: '',
            fontSize_sizes: '8/8px;9/9px;10/10px;11/11px;12/12px;14/14px;16/16px;18/18px;20/20px;22/22px;24/24px;26/26px;28/28px;36/36px;48/48px;72/72px;',
            font_names: 'Arial/Arial, Helvetica, sans-serif;Times New Roman/Times New Roman, serif;Verdana/Verdana, Geneva, sans-serif;Tahoma/Tahoma, Geneva, sans-serif;Courier New/Courier New, Courier, monospace;',
            filebrowserUploadUrl: '/uploader/upload.php',
            
        });
    }

    if($('#editor-demo3').length) {
        CKEDITOR.replace('editor-demo3', {
            uiColor: '#CCEAEE'
        });
    }

    if($('#email-compose-editor').length) {
        CKEDITOR.replace('email-compose-editor', {
            toolbarGroups: [{
                "name": "basicstyles",
                "groups": ["basicstyles"]
            },
                {
                    "name": "links",
                    "groups": ["links"]
                },
                {
                    "name": "paragraph",
                    "groups": ["list", "blocks"]
                },
                {
                    "name": "insert",
                    "groups": ["insert"]
                }
            ],
            removeButtons: 'Underline,Strike,Subscript,Superscript,Anchor,Styles,Specialchar'
        });
    }

});

if($('#editor-demo4').length) {
    CKEDITOR.disableAutoInline = true;
    CKEDITOR.inline('editor-demo4');
}

if($('#editor-demo5').length) {
    CKEDITOR.disableAutoInline = true;
    CKEDITOR.inline('editor-demo5');
}

if($('#editor-demo6').length) {
    CKEDITOR.disableAutoInline = true;
    CKEDITOR.inline('editor-demo6');
}