<template>
  <svg viewBox="0 0 900 240" preserveAspectRatio="xMaxYMax slice" aria-hidden="true">
    <defs>
      <path id="pine" d="M0 0 -6 18 -3 17 -10 31 -6 30 -14 47 -2 45 -2 52 2 52 2 45 14 47 6 30 10 31 3 17 6 18Z"/>
      <g id="tower-floor">
        <path d="M-13 0H13L10 13H-10Z"/>
        <path d="M-12 1H1V12H-10Z" fill="var(--ridge)"/>
        <path d="M-11 3H11" stroke="var(--mist)" opacity=".65"/>
      </g>
    </defs>
    <circle cx="590" cy="92" r="55" fill="var(--sunlight)" opacity=".26"/>
    <circle cx="590" cy="92" r="43" fill="var(--sunlight)"/>
    <g fill="var(--cloud)">
      <path d="M309 78q8-12 26-10c8-25 45-29 59-2q18-6 33 12Z"/>
      <path d="M701 61q10-9 24-7c9-21 38-19 46-2q12-3 24 9Z"/>
      <path d="M505 105q12-9 22-7q18-21 36 0l32 7Z"/>
    </g>
    <path d="M0 166 161 115 215 128 302 90 327 95 369 83 438 112 470 108 543 137 635 104 652 107 755 74 783 80 844 52 900 64V240H0Z" fill="var(--mist)"/>
    <path d="M0 173 235 135 313 146 401 113 445 129 473 123 552 151 696 117 728 123 833 83 858 88 900 70V240H0Z" fill="var(--hill)"/>
    <g fill="var(--ridge)">
      <path d="M439 176v-22h20v-15h13v18h16v-36h18v24h8v-14h12v29h44v-24h14v-7h6v7h5v16h8v-41h15v31h20v20h51v-55h15v35h9v-18h25v38h40v26Z"/>
      <g transform="translate(661 45)">
        <path d="M-2 0V-21H2V0H6V13H-6V0ZM-10 109H10L16 135H-16Z" fill="var(--forest)"/>
        <use v-for="n in 8" :key="n" href="#tower-floor" :y="n * 13" fill="var(--forest)"/>
      </g>
    </g>
    <path d="M0 179Q155 101 302 146T545 169Q619 148 696 156T900 107V240H0Z" fill="var(--ridge)"/>
    <path d="M0 181H900V240H0Z" fill="var(--water)"/>
    <path d="M325 185H615M488 194h91m-66 9h105m-204 9h84m32 13h149m-288 7h63" stroke="var(--cloud)" stroke-width="2" stroke-linecap="round"/>
    <path d="M0 151Q184 110 318 172Q352 189 453 197Q393 203 278 200L390 240H0ZM900 104Q830 111 765 153T583 191H900Z" fill="var(--forest)"/>
    <g fill="var(--forest)">
      <use v-for="(x,i) in [708,727,740,763,780,801,819,845,861]" :key="x" href="#pine" :transform="`translate(${x} ${182-i*7}) scale(${0.5+i%3*0.2}) translate(0 -50)`"/>
    </g>
    <g fill="var(--near)">
      <path d="M555 240Q664 209 722 204T900 138V240Z"/>
      <use v-for="(x,i) in [713,735,767,793,805,839,865,892]" :key="x" href="#pine" :transform="`translate(${x} ${215-i*5}) scale(${0.54+i*0.19+i%2*0.44}) translate(0 -50)`"/>
    </g>
    <path d="M425 46q8-2 13 5 3-8 11-9m15 22q6-2 10 3 2-6 9-7m-24-27q6-1 9 4 4-6 10-6" fill="none" stroke="var(--forest)" stroke-width="2.5" stroke-linecap="round"/>
  </svg>
</template>

<style scoped>
svg {
  --mist: #b6e1ce;
  --cloud: #fffef0;
  --sunlight: #ffcd76;
  --hill: #91ceba;
  --ridge: #5db39d;
  --forest: #268571;
  --water: #a6e3d4;
  --near: #105748;
}
:global([data-theme="dark"] .home-landscape) { filter: brightness(.65) saturate(.8); }
</style>
