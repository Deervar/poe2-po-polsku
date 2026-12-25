import fs from 'fs';import path from 'path';import {loadSchema,ValidFor} from '../src/schema.mjs';import {readScalarStrings} from '../src/datWriter.mjs';
import {cacheEntryHealthy} from '../src/translate.mjs';import {readDatFile} from '../src/poedat.mjs';
import {makeLoader} from '../src/loader.mjs';
const sc=await loadSchema();const L=await makeLoader(process.env.PATCHED_DIR || 'out/patched');const O='out/source-en/Data/Balance/';
let n=0,ch=0,bad=[],left=0,dia=0,rows=0;const cols={},show={};
for(const f of fs.readdirSync('out/staging/Data/Balance')){const t=f.slice(0,-7),a=fs.readFileSync(O+f),b=Buffer.from(await L.getFileContents('Data/Balance/'+f));
 const x=readScalarStrings(a,t,sc,ValidFor.PoE2),y=readScalarStrings(b,t,sc,ValidFor.PoE2);n++;
 for(const c in x){if(x[c].length!==y[c].length)bad.push('rows '+t);for(let i=0;i<x[c].length;i++)if(x[c][i]!==y[c][i]){ch++;cols[t+'.'+c]=(cols[t+'.'+c]||0)+1;if(!cacheEntryHealthy(x[c][i],y[c][i]))bad.push(t+'.'+c+' '+x[c][i].slice(0,60)+' => '+y[c][i].slice(0,60));if(/[❲❳❮❯\u200b]/.test(y[c][i]))left++;if(/Ł/.test(y[c][i]))dia++}}
}
console.log('tables',n,'changed strings',ch,'broken',bad.length,'leftovers',left,'capital Ł',dia);console.log(bad.slice(0,10));
const words=/implementation|script|file|path|^id$|stance|code|bone|shape/i;console.log('suspicious columns',Object.entries(cols).filter(([k])=>words.test(k.split('.')[1])));
const y=readScalarStrings(Buffer.from(await L.getFileContents('Data/Balance/ClientStrings.datc64')),'ClientStrings',sc,ValidFor.PoE2);
for(const id of ['PartyLeave','Inventory','Cancel','Resume','DeathScreenVisibility'])console.log(id,y.Id.indexOf(id)>=0?y.Text[y.Id.indexOf(id)]:'-');
const q=readScalarStrings(Buffer.from(await L.getFileContents('Data/Balance/BuffDefinitions.datc64')),'BuffDefinitions',sc,ValidFor.PoE2);console.log('Buffs',q.Name.filter(Boolean).slice(0,6),(q.Implementation||[]).filter(Boolean).slice(0,6));
const csd=Buffer.from(await L.getFileContents('Data/StatDescriptions/stat_descriptions.csd')).toString('utf16le');console.log(csd.split(/\r?\n/).filter(l=>/[ąęłżźćś]/.test(l)&&/pułapek|Krwiożerc|Minion|Sługi/.test(l)).slice(0,6));
console.log('csd blocks equal',['no_description','description'].map(w=>csd.split(w).length));
