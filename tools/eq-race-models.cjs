// EverQuest race id to model code: male, female, neither. From 19 on, races of later expansions follow (RaceData.txt of the client).
const MODELS = {};
for (const line of `1 hum huf|2 bam baf|3 erm erf|4 elm elf|5 him hif|6 dam daf|7 ham haf|8 dwm dwf|9 trm trf|10 ogm ogf|11 hom hof|12 gnm gnf|13 avi|14 wer|15 brm brf|16 cen|17 gol|18 gia|21 beh|22 bet|23 cpm cpf|24 fis|25 faf|26 fmt.frog|27 fmt.frog|28 fun|29 gar|30 ivm|31 cub|32 gem gef|33 ghu|34 bat|35 eel|36 rat|37 sna|38 spi|39 gnn|40 gob|41 gor|42 wol wof|43 bea|44 fpm|45 dml|46 imp|47 gri|48 kob|49 dra|50 lim lif|51 liz|52 mim|53 min|54 orc|55 bgm|56 pif|57 drm drf|58 sol|60 ske|61 sha|62 tun|63 tig|64 tre|65 dvm|66 ral|67 hhm|68 ten|69 wil|70 zom zof|71 qcm qcf|74 pir|75 ele|76 pum|77 ngm|78 egm|79 bix|80 rea|81 rim rif|82 sca|83 sku|84 sne|85 spe|86 sph|87 arm|88 clm clf|89 drk|90 hlm hlf|91 all|92 grm grf|93 okm okf|94 kam kaf|95 caz|96 coc|98 vsm vsf|99 den|100 der|101 efr|102 frt|103 ked|104 lee|105 swo|106 fem fef|107 mam|108 eey|109 was|110 mer|111 har|112 gfm gff|113 dri|116 sea|117 gdm|118 gem gef|120 woe|121 grg|122 dru|123 inn|124 uni|125 peg|126 dji|127 ivm|154 fdr|156 vrm|\
19 trk|20 vst|59 bgg|119 stc|128 ikm ikf ikm|129 scr|130 kem kef kem|131 srw|133 lyc|134 mos|135 rhi|\
136 xal|137 kgo|138 yet|139 icm icf icn|140 fgi|144 brn|145 goo|146 ssn|147 sim sif sim|148 bac|149 isc|\
150 ero|151 tri|153 bri|155 ssk|157 wyv|158 wur|159 dev|160 ikg|161 iks|162 mep|163 rap|164 sgo|165 sed|\
166 ikh|167 suc|168 fmo|169 btm|170 sde|172 mtc|173 tot|174 spc|175 ena|176 sbu|177 wal|178 rgm|181 yak|\
183 com cof cok|184 dr2|185 hag|187 sir|188 fsg|189 stm stm stg|190 otm|191 wlm|192 ccd|193 abh|194 stu|\
195 bwd|196 gdr|198 pri|199 skn|200 rhp|201 unb|202 gmm gmf gmn|203 vac|205 kha|206 owb|207 rnb|208 vpm|\
209 eel|212 fel|213 wet|214 tho|215 teg|216 hsm hsf hsn|217 shm shf shn|218 fug|219 vol|220 sgr|221 sch|\
222 zel|223 lcr|224 sdm sdf sdm|225 snn|226 srv|227 shr|228 gal|229 net|230 akm akn akm|231 spr|232 sow|\
233 gsm gsf gsn|234 kes|235 muh|236 ser|237 rem|238 vsk|239 vsg|241 luj|242 nyd|243 nym|244 trn|245 wrf|\
246 tmr|247 sro|248 clg|249 clb|250 skb|251 goj|253 dsb|254 srg|255 btx|256 tbu|257 trt|258 veg|259 cro|\
260 nbt|261 slg|263 tin|264 nmw|265 mal|266 kop|267 lep|268 bub|269 buu|270 pus|271 wmp|272 str|273 jub|\
274 brc|275 glc|276 cwb|277 nmg|278 kar|279 brv|280 ggl|281 moi|283 sar|284 fen|285 trw|286 npt|287 nmh|\
288 raz|289 vaz|290 taz|291 amp|292 emp|293 fmp|294 nmp|295 zeb|296 mar|297 udk|298 rth|299 xeg|300 gtd|\
302 crb|303 phx phy phx|304 tmt|305 pbr|306 sta|307 ssa|308 skr|309 svo|310 sma|311 stf|312 sce|313 wrw|\
314 wru|315 krk|316 paf|317 qzt|319 wrb|320 efe|321 wbu|322 bkn|323 aam|324 udf|325 rzm|326 spd|327 spl|\
328 zbc|329 btp`.split('|')) {
    const [id, m, f, n] = line.split(' ');
    MODELS[id] = [m, f ?? m, n ?? m];
}
module.exports = MODELS;
