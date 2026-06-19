using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "codditt", "rtp2_prograut")]
[Table("TTPESSCO2")]
public partial class TTPESSCO2
{
    [Key]
    public int instid { get; set; }

    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// progr. automatico per la elab. di stampa
    /// </summary>
    [Key]
    public int rtp2_prograut { get; set; }

    /// <summary>
    /// progr del record padre (TTPESSCO)
    /// </summary>
    public int rtp2_prograutp { get; set; }

    /// <summary>
    /// instid del record padre (TTPESCCO)
    /// </summary>
    public int rtp2_instidp { get; set; }

    /// <summary>
    /// progressivo di pagcomp/ritenut (per chiave ...)
    /// </summary>
    public int rtp2_progr { get; set; }

    /// <summary>
    /// numero rata (per chiave...)
    /// </summary>
    public short rtp2_numrata { get; set; }

    /// <summary>
    /// anno competenza (calcolato sulle opziini di stampa)
    /// </summary>
    public short rtp2_annoc { get; set; }
}
