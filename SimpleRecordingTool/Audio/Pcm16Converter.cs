using System;
using NAudio.Wave;

namespace SimpleRecordingTool.Audio
{
    /// <summary>
    /// 16 位 PCM 转换器
    /// 把采集设备输出的原始数据统一转换为 16 位 PCM，并顺带计算峰值
    /// 采样率与声道数保持不变，不做重采样，避免引入音质损失
    /// </summary>
    internal static class Pcm16Converter
    {
        /// <summary>
        /// 把采集缓冲区转换为 16 位 PCM 字节数组
        /// </summary>
        /// <param name="buffer">采集缓冲区</param>
        /// <param name="count">有效字节数</param>
        /// <param name="sourceFormat">采集设备的波形格式</param>
        /// <param name="peak">转换过程中得到的归一化峰值，范围 0 到 1</param>
        /// <returns>16 位 PCM 字节数组，长度为完整帧数对应的字节数</returns>
        /// <exception cref="NotSupportedException">源格式不在支持列表中时抛出</exception>
        public static byte[] Convert(byte[] buffer, int count, WaveFormat sourceFormat, out float peak)
        {
            peak = 0f;

            if (buffer == null || count <= 0 || sourceFormat == null)
            {
                return new byte[0];
            }

            int bytesPerSample = sourceFormat.BitsPerSample / 8;
            int channels = sourceFormat.Channels;
            int frameSize = bytesPerSample * channels;
            if (frameSize <= 0)
            {
                return new byte[0];
            }

            int frames = count / frameSize;
            if (frames <= 0)
            {
                return new byte[0];
            }

            int sampleCount = frames * channels;
            var result = new byte[sampleCount * 2];

            if (sourceFormat.Encoding == WaveFormatEncoding.Pcm && sourceFormat.BitsPerSample == 16)
            {
                Buffer.BlockCopy(buffer, 0, result, 0, result.Length);
                peak = MeasurePcm16Peak(result);
                return result;
            }

            float maxPeak = 0f;
            for (int i = 0; i < sampleCount; i++)
            {
                int offset = i * bytesPerSample;
                float sample = ReadSample(buffer, offset, sourceFormat);
                float magnitude = Math.Abs(sample);
                if (magnitude > maxPeak)
                {
                    maxPeak = magnitude;
                }

                short value = ToPcm16(sample);
                result[i * 2] = (byte)(value & 0xFF);
                result[i * 2 + 1] = (byte)((value >> 8) & 0xFF);
            }

            peak = maxPeak > 1f ? 1f : maxPeak;
            return result;
        }

        /// <summary>
        /// 读取单个采样并归一化到 -1 到 1
        /// </summary>
        /// <param name="buffer">采集缓冲区</param>
        /// <param name="offset">采样起始偏移</param>
        /// <param name="format">采集设备的波形格式</param>
        /// <returns>归一化后的采样值</returns>
        /// <exception cref="NotSupportedException">源格式不在支持列表中时抛出</exception>
        private static float ReadSample(byte[] buffer, int offset, WaveFormat format)
        {
            if (format.Encoding == WaveFormatEncoding.IeeeFloat && format.BitsPerSample == 32)
            {
                return BitConverter.ToSingle(buffer, offset);
            }

            if (format.Encoding != WaveFormatEncoding.Pcm)
            {
                throw new NotSupportedException(
                    "不支持的采集格式：" + format.Encoding + " / " + format.BitsPerSample + " bit");
            }

            switch (format.BitsPerSample)
            {
                case 16:
                    return BitConverter.ToInt16(buffer, offset) / 32768f;
                case 24:
                    int value24 = buffer[offset]
                        | (buffer[offset + 1] << 8)
                        | (buffer[offset + 2] << 16);
                    if ((value24 & 0x800000) != 0)
                    {
                        value24 |= unchecked((int)0xFF000000);
                    }
                    return value24 / 8388608f;
                case 32:
                    return BitConverter.ToInt32(buffer, offset) / 2147483648f;
                default:
                    throw new NotSupportedException(
                        "不支持的采集位深：" + format.BitsPerSample + " bit");
            }
        }

        /// <summary>
        /// 把归一化采样值转换为 16 位 PCM 采样值
        /// 超出范围的采样按边界截断，避免产生爆音
        /// </summary>
        /// <param name="sample">归一化采样值</param>
        /// <returns>16 位 PCM 采样值</returns>
        private static short ToPcm16(float sample)
        {
            if (sample >= 1f)
            {
                return short.MaxValue;
            }

            if (sample <= -1f)
            {
                return short.MinValue;
            }

            return (short)(sample * 32767f);
        }

        /// <summary>
        /// 计算 16 位 PCM 数据的归一化峰值
        /// </summary>
        /// <param name="pcm">16 位 PCM 字节数组</param>
        /// <returns>归一化峰值，范围 0 到 1</returns>
        private static float MeasurePcm16Peak(byte[] pcm)
        {
            int max = 0;
            for (int i = 0; i + 1 < pcm.Length; i += 2)
            {
                int value = (short)(pcm[i] | (pcm[i + 1] << 8));
                int magnitude = value < 0 ? -value : value;
                if (magnitude > max)
                {
                    max = magnitude;
                }
            }

            return max / 32768f;
        }
    }
}
