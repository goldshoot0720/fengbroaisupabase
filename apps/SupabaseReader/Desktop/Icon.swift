import AppKit

// Render the database rows at each native icon resolution.
for size in [16, 32, 128, 256, 512] {
    for scale in [1, 2] {
        let pixels = size * scale
        let bitmap = NSBitmapImageRep(bitmapDataPlanes: nil, pixelsWide: pixels,
            pixelsHigh: pixels, bitsPerSample: 8, samplesPerPixel: 4, hasAlpha: true,
            isPlanar: false, colorSpaceName: .deviceRGB, bytesPerRow: 0, bitsPerPixel: 0)!
        let context = NSGraphicsContext(bitmapImageRep: bitmap)!
        NSGraphicsContext.current = context
        let factor = CGFloat(pixels) / 1024
        context.cgContext.scaleBy(x: factor, y: factor)
        let tile = NSBezierPath(roundedRect: NSMakeRect(92, 92, 840, 840), xRadius: 194, yRadius: 194)
        let dark = NSColor(srgbRed: 0.03, green: 0.24, blue: 0.18, alpha: 1)
        let light = NSColor(srgbRed: 0.01, green: 0.62, blue: 0.34, alpha: 1)
        NSGradient(starting: dark, ending: light)!.draw(in: tile, angle: 65)
        for y: CGFloat in [290, 460, 630] {
            NSColor(srgbRed: 0.62, green: 1, blue: 0.81, alpha: 1).setFill()
            NSBezierPath(roundedRect: NSMakeRect(245, y, 534, 130), xRadius: 34, yRadius: 34).fill()
            dark.setFill()
            NSBezierPath(ovalIn: NSMakeRect(300, y+43, 44, 44)).fill()
        }
        context.flushGraphics()
        let suffix = scale == 2 ? "@2x" : ""
        let file = "icon_\(size)x\(size)\(suffix).png"
        let folder = URL(fileURLWithPath: CommandLine.arguments[1])
        try bitmap.representation(using: .png, properties: [:])!.write(to: folder.appendingPathComponent(file))
    }
}
