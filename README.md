<svg xmlns="http://www.w3.org/2000/svg"
     xmlns:xlink="http://www.w3.org/1999/xlink"
     width="900" height="300"
     viewBox="0 0 900 300">

  <defs>
    <linearGradient id="bg" x1="0" y1="0" x2="1" y2="1">
      <stop offset="0%" stop-color="#001a08"/>
      <stop offset="100%" stop-color="#000000"/>
    </linearGradient>

    <filter id="glow">
      <feGaussianBlur stdDeviation="4" result="blur"/>
      <feMerge>
        <feMergeNode in="blur"/>
        <feMergeNode in="SourceGraphic"/>
      </feMerge>
    </filter>
  </defs>

  <rect width="900" height="300" rx="18" fill="url(#bg)"/>

  <image
    xlink:href="https://media.giphy.com/media/3o7aD2saalBwwftBIY/giphy.gif"
    x="0" y="0" width="900" height="300"
    preserveAspectRatio="xMidYMid slice"
    opacity="0.55"/>

  <rect width="900" height="300" rx="18"
        fill="#001000" opacity="0.35"/>

  <text x="450" y="125"
        text-anchor="middle"
        font-family="monospace"
        font-size="65"
        font-weight="bold"
        fill="#00ff66"
        filter="url(#glow)">
    PBinary
  </text>

  <text x="450" y="175"
        text-anchor="middle"
        font-family="monospace"
        font-size="20"
        fill="#7dffab">
    01010000 01000010 01101001 01101110
  </text>

  <text x="450" y="225"
        text-anchor="middle"
        font-family="monospace"
        font-size="16"
        fill="#00cc55">
    SOFTWARE ENGINEERING | ARTIFICIAL INTELLIGENCE
  </text>

  <rect x="2" y="2" width="896" height="296"
        rx="18" fill="none"
        stroke="#00ff66" stroke-width="2"
        opacity="0.8"/>
</svg>
