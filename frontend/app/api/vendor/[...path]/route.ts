import { NextRequest, NextResponse } from "next/server";

const backendBase = process.env.NEXT_BACKEND_URL ?? "http://localhost:8081";

async function proxy(request: NextRequest, params: { path: string[] }) {
  const joinedPath = params.path.join("/");
  const targetUrl = new URL(`/api/vendor/${joinedPath}`, backendBase);

  request.nextUrl.searchParams.forEach((value, key) => {
    targetUrl.searchParams.append(key, value);
  });

  const method = request.method;
  const isBodyMethod = method !== "GET" && method !== "HEAD";

  const response = await fetch(targetUrl, {
    method,
    headers: {
      "Content-Type": "application/json"
    },
    body: isBodyMethod ? await request.text() : undefined,
    cache: "no-store"
  });

  const text = await response.text();
  return new NextResponse(text, {
    status: response.status,
    headers: {
      "Content-Type": response.headers.get("Content-Type") ?? "application/json"
    }
  });
}

export async function GET(request: NextRequest, { params }: { params: { path: string[] } }) {
  return proxy(request, params);
}

export async function POST(request: NextRequest, { params }: { params: { path: string[] } }) {
  return proxy(request, params);
}
