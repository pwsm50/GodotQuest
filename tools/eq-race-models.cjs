// EverQuest race id to model code: male, female, neither.
const MODELS = {};
for (const line of `1 hum huf|2 bam baf|3 erm erf|4 elm elf|5 him hif|6 dam daf|7 ham haf|8 dwm dwf|9 trm trf|10 ogm ogf|11 hom hof|12 gnm gnf|13 avi|14 wer|15 brm brf|16 cen|17 gol|18 gia|21 beh|22 bet|23 cpm cpf|24 fis|25 faf|26 fmt.frog|27 fmt.frog|28 fun|29 gar|30 ivm|31 cub|32 gem gef|33 ghu|34 bat|35 eel|36 rat|37 sna|38 spi|39 gnn|40 gob|41 gor|42 wol wof|43 bea|44 fpm|45 dml|46 imp|47 gri|48 kob|49 dra|50 lim lif|51 liz|52 mim|53 min|54 orc|55 bgm|56 pif|57 drm drf|58 sol|60 ske|61 sha|62 tun|63 tig|64 tre|65 dvm|66 ral|67 hhm|68 ten|69 wil|70 zom zof|71 qcm qcf|74 pir|75 ele|76 pum|77 ngm|78 egm|79 bix|80 rea|81 rim rif|82 sca|83 sku|84 sne|85 spe|86 sph|87 arm|88 clm clf|89 drk|90 hlm hlf|91 all|92 grm grf|93 okm okf|94 kam kaf|95 caz|96 coc|98 vsm vsf|99 den|100 der|101 efr|102 frt|103 ked|104 lee|105 swo|106 fem fef|107 mam|108 eey|109 was|110 mer|111 har|112 gfm gff|113 dri|116 sea|117 gdm|118 gem gef|120 woe|121 grg|122 dru|123 inn|124 uni|125 peg|126 dji|127 ivm|154 fdr|156 vrm`.split('|')) {
    const [id, m, f] = line.split(' ');
    MODELS[id] = [m, f ?? m, m];
}
module.exports = MODELS;
