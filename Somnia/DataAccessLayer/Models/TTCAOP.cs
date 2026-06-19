using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "instid", "tt_codorga")]
[Table("TTCAOP")]
public partial class TTCAOP
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Cod. organig
    /// </summary>
    [Key]
    public int tt_codorga { get; set; }

    /// <summary>
    /// Cognome e nome da organig
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? tt_desorga { get; set; }

    /// <summary>
    /// Tempo giorno 1 mattino
    /// </summary>
    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo01m { get; set; }

    /// <summary>
    /// num. impegni giorno 1 mattino
    /// </summary>
    public short tt_nimp01m { get; set; }

    /// <summary>
    /// Tempo giorno 1 pom
    /// </summary>
    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo01p { get; set; }

    /// <summary>
    /// num. impegni giorno 1 pom
    /// </summary>
    public short tt_nimp01p { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo02m { get; set; }

    public short tt_nimp02m { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo02p { get; set; }

    public short tt_nimp02p { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo03m { get; set; }

    public short tt_nimp03m { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo03p { get; set; }

    public short tt_nimp03p { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo04m { get; set; }

    public short tt_nimp04m { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo04p { get; set; }

    public short tt_nimp04p { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo05m { get; set; }

    public short tt_nimp05m { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo05p { get; set; }

    public short tt_nimp05p { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo06m { get; set; }

    public short tt_nimp06m { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo06p { get; set; }

    public short tt_nimp06p { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo07m { get; set; }

    public short tt_nimp07m { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo07p { get; set; }

    public short tt_nimp07p { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo08m { get; set; }

    public short tt_nimp08m { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo08p { get; set; }

    public short tt_nimp08p { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo09m { get; set; }

    public short tt_nimp09m { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo09p { get; set; }

    public short tt_nimp09p { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo10m { get; set; }

    public short tt_nimp10m { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo10p { get; set; }

    public short tt_nimp10p { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo11m { get; set; }

    public short tt_nimp11m { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo11p { get; set; }

    public short tt_nimp11p { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo12m { get; set; }

    public short tt_nimp12m { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo12p { get; set; }

    public short tt_nimp12p { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo13m { get; set; }

    public short tt_nimp13m { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo13p { get; set; }

    public short tt_nimp13p { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo14m { get; set; }

    public short tt_nimp14m { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo14p { get; set; }

    public short tt_nimp14p { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo15m { get; set; }

    public short tt_nimp15m { get; set; }

    [StringLength(26)]
    [Unicode(false)]
    public string? tt_tempo15p { get; set; }

    public short tt_nimp15p { get; set; }
}
