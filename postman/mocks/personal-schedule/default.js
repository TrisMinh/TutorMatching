// Contract fixture for real Gateway HTTP failure/authorization checks. No real accounts.
const http = require('http');
http.createServer(async (req,res)=>{
 const send=(status,data)=>{res.writeHead(status,{'Content-Type':'application/json'});res.end(JSON.stringify(data));};
 let claims={};try{claims=JSON.parse(Buffer.from((req.headers.authorization||'').split('.')[1],'base64url'));}catch{}
 if(!req.headers.authorization)return send(401,{});
 if(req.url==='/api/v1/courses/mine')return send(200,[]);
 if(req.url==='/api/v1/bookings'){
  if(claims.sub==='22222222-2222-4222-8222-222222222222')return send(503,{error:'Injected scheduling outage'});
  if(claims.sub==='33333333-3333-4333-8333-333333333333'){res.writeHead(200,{'Content-Type':'application/json'});return res.end('{invalid');}
  return send(200,[]);
 }
 return send(501,{error:'Outside personal schedule simulation contract'});
}).listen(process.env.PORT);
