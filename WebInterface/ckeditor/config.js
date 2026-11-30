/**
* @license Copyright (c) 2003-2017, CKSource - Frederico Knabben. All rights reserved.
* For licensing, see LICENSE.md or http://ckeditor.com/license
*/

//CKEDITOR.editorConfig = function( config ) {
//Define changes to default configuration here. For example:
//};

CKEDITOR.editorConfig = function (config) {
    config.toolbarGroups = [
        { name: 'document', groups: ['mode', 'document', 'doctools'] },
        { name: 'clipboard', groups: ['clipboard', 'undo'] },
        { name: 'editing', groups: ['find', 'selection', 'spellchecker', 'editing'] },
        { name: 'forms', groups: ['forms'] },
        { name: 'insert', groups: ['insert'] },
        { name: 'paragraph', groups: ['list', 'indent', 'blocks', 'align', 'bidi', 'paragraph'] },
        '/',
        { name: 'basicstyles', groups: ['basicstyles', 'cleanup'] },
        { name: 'links', groups: ['links'] },
        { name: 'styles', groups: ['styles'] },
        { name: 'colors', groups: ['colors'] },
        { name: 'tools', groups: ['tools'] },
        { name: 'others', groups: ['others'] },
        { name: 'about', groups: ['about'] }
    ];

    // Tirei o Source da lista
    //config.removeButtons = 'Print,Superscript,Subscript,BidiLtr,BidiRtl,Maximize,Smiley,SpecialChar,Blockquote';
    config.removeButtons = 'Save,NewPage,Templates,Form,Checkbox,Radio,TextField,Textarea,Select,Button,ImageButton,HiddenField,Flash,CreateDiv,Language,Anchor,About,ShowBlocks';

    config.extraPlugins = 'pastebase64,imagepaste,sourcearea';

    // Permite iframe e div com atributos
    config.extraAllowedContent = 'iframe[*]; div[*]';
};