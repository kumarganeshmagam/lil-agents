import AppKit
import CoreGraphics

/// Generates a walk-cycle sprite sheet (array of CGImage frames) using CoreGraphics.
/// No external assets required — everything is drawn programmatically.
struct CharacterSpriteGenerator {

    /// Returns 8 CGImages forming one complete walk cycle for a character.
    /// - Parameters:
    ///   - isFemale: Adds hair bumps on top of the head when true.
    ///   - color: Fill/stroke color for the character.
    ///   - size: Logical (point) size of each frame.
    static func generateFrames(isFemale: Bool, color: NSColor, size: CGSize) -> [CGImage] {
        (0..<8).compactMap { frame in
            generateFrame(frame: frame, isFemale: isFemale, color: color, size: size)
        }
    }

    // MARK: - Private

    private static func generateFrame(
        frame: Int,
        isFemale: Bool,
        color: NSColor,
        size: CGSize
    ) -> CGImage? {

        let scale: CGFloat = 2          // retina / @2x
        let w = Int(size.width * scale)
        let h = Int(size.height * scale)

        guard let ctx = CGContext(
            data: nil,
            width: w, height: h,
            bitsPerComponent: 8,
            bytesPerRow: 0,
            space: CGColorSpaceCreateDeviceRGB(),
            bitmapInfo: CGImageAlphaInfo.premultipliedLast.rawValue
        ) else { return nil }

        ctx.scaleBy(x: scale, y: scale)

        let t      = CGFloat(frame) / 8.0      // 0 → 1 over one full cycle
        let phase  = t * 2 * .pi
        let cx     = size.width / 2
        let u      = size.height / 100         // 1 "unit" = 1% of frame height

        let charColor = color.cgColor

        // ── Head ────────────────────────────────────────────────────────────
        let headR  = 11 * u
        let headCY = size.height - 15 * u
        ctx.setFillColor(charColor)
        ctx.fillEllipse(in: CGRect(
            x: cx - headR, y: headCY - headR,
            width: headR * 2, height: headR * 2
        ))

        // Eyes — two small white dots
        let eyeR: CGFloat = 1.8 * u
        let eyeY = headCY + 2 * u
        ctx.setFillColor(CGColor(gray: 1, alpha: 0.9))
        for ex in [cx - 4 * u, cx + 4 * u] {
            ctx.fillEllipse(in: CGRect(x: ex - eyeR, y: eyeY - eyeR,
                                       width: eyeR * 2, height: eyeR * 2))
        }

        // Hair bumps for female character
        if isFemale {
            ctx.setFillColor(charColor)
            let bumpR: CGFloat = 5 * u
            for bx: CGFloat in [-6 * u, 0, 6 * u] {
                ctx.fillEllipse(in: CGRect(
                    x: cx + bx - bumpR,
                    y: headCY + headR - bumpR * 0.5,
                    width: bumpR * 2, height: bumpR * 2
                ))
            }
        }

        // ── Neck + torso ─────────────────────────────────────────────────────
        let shoulderY = headCY - headR - 1 * u
        let hipY      = shoulderY - 28 * u

        ctx.setStrokeColor(charColor)
        ctx.setLineCap(.round)
        ctx.setLineJoin(.round)
        ctx.setLineWidth(3.5 * u)
        strokeLine(ctx, from: CGPoint(x: cx, y: shoulderY), to: CGPoint(x: cx, y: hipY))

        // ── Arms ──────────────────────────────────────────────────────────────
        // Left arm swings forward while right leg swings forward (natural gait)
        let armSwing: CGFloat = 0.55                          // max angle radians
        let rightArmAngle = armSwing * sin(phase)             // right arm swings back when left leg goes forward
        let leftArmAngle  = armSwing * sin(phase + .pi)

        let armLen  = 18 * u
        let elbowLen = armLen * 0.55
        let forearmLen = armLen * 0.45

        ctx.setLineWidth(3 * u)

        // Upper arm origin is just below shoulder
        let armOriginY = shoulderY - 5 * u

        // Right arm (character's right = screen left when facing right)
        let rUpperEnd = CGPoint(x: cx - elbowLen * sin(rightArmAngle),
                                y: armOriginY - elbowLen * cos(rightArmAngle))
        let rForearmEnd = CGPoint(x: rUpperEnd.x - forearmLen * sin(rightArmAngle * 0.5),
                                  y: rUpperEnd.y - forearmLen * cos(rightArmAngle * 0.5) + 2 * u)
        strokeLine(ctx, from: CGPoint(x: cx, y: armOriginY), to: rUpperEnd)
        strokeLine(ctx, from: rUpperEnd, to: rForearmEnd)

        // Left arm
        let lUpperEnd = CGPoint(x: cx + elbowLen * sin(leftArmAngle),
                                y: armOriginY - elbowLen * cos(leftArmAngle))
        let lForearmEnd = CGPoint(x: lUpperEnd.x + forearmLen * sin(leftArmAngle * 0.5),
                                  y: lUpperEnd.y - forearmLen * cos(leftArmAngle * 0.5) + 2 * u)
        strokeLine(ctx, from: CGPoint(x: cx, y: armOriginY), to: lUpperEnd)
        strokeLine(ctx, from: lUpperEnd, to: lForearmEnd)

        // ── Legs ──────────────────────────────────────────────────────────────
        let legSwing: CGFloat = 0.50
        let rightLegAngle = legSwing * sin(phase)
        let leftLegAngle  = legSwing * sin(phase + .pi)

        let thighLen  = 16 * u
        let shinLen   = 15 * u

        ctx.setLineWidth(4 * u)

        // Right leg
        let rKnee = CGPoint(x: cx - thighLen * sin(rightLegAngle),
                            y: hipY - thighLen * cos(rightLegAngle))
        let rFoot = CGPoint(x: rKnee.x - shinLen * sin(rightLegAngle * 0.4),
                            y: rKnee.y - shinLen)
        strokeLine(ctx, from: CGPoint(x: cx, y: hipY), to: rKnee)
        strokeLine(ctx, from: rKnee, to: rFoot)

        // Left leg
        let lKnee = CGPoint(x: cx + thighLen * sin(leftLegAngle),
                            y: hipY - thighLen * cos(leftLegAngle))
        let lFoot = CGPoint(x: lKnee.x + shinLen * sin(leftLegAngle * 0.4),
                            y: lKnee.y - shinLen)
        strokeLine(ctx, from: CGPoint(x: cx, y: hipY), to: lKnee)
        strokeLine(ctx, from: lKnee, to: lFoot)

        return ctx.makeImage()
    }

    private static func strokeLine(_ ctx: CGContext, from a: CGPoint, to b: CGPoint) {
        ctx.beginPath()
        ctx.move(to: a)
        ctx.addLine(to: b)
        ctx.strokePath()
    }
}
