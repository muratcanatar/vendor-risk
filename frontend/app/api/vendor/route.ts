import { NextRequest, NextResponse } from "next/server";

const backendBase = process.env.NEXT_BACKEND_URL ?? "http://localhost:8081";

export async function POST(request: NextRequest) {
  const response = await fetch(`${backendBase}/api/vendor`, {
    method: "POST",
    headers: { "Content-Type": "application/json" },
    body: await request.text(),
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
