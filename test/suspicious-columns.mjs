import fs from 'fs';import {loadSchema,ValidFor} from '../src/schema.mjs';import {readScalarStrings} from '../src/datWriter.mjs';
const sc=await loadSchema();const O='out/source-en/Data/Balance/',P='out/staging/Data/Balance/';
const disp=/name$|names$|text|title|description|display|label|tooltip|flavour|message|header|caption|hint/i;
for(const f of fs.readdirSync(P)){const t=f.slice(0,-7),x=readScalarStrings(fs.readFileSync(O+f),t,sc,ValidFor.PoE2),y=readScalarStrings(fs.readFileSync(P+f),t,sc,ValidFor.PoE2);
 for(const c in x){const d=[];x[c].forEach((v,i)=>{if(v!==y[c][i])d.push(v+'→'+y[c][i])});if(!d.length)continue;const all=x[c].filter(Boolean),tok=all.filter(v=>!/\s/.test(v)).length/all.length;
 if(!disp.test(c)||tok>0.8)console.log(`${t}.${c} ${d.length}/${all.length} tok ${tok.toFixed(2)}: ${[...new Set(d)].slice(0,4).map(s=>s.slice(0,70)).join(' | ')}`)}}
