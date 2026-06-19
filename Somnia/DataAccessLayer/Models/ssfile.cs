using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// File delle Aree download (SS)
/// </summary>
[PrimaryKey("adf_progr", "codditt")]
public partial class ssfile
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// chiave: numero progressivo
    /// </summary>
    [Key]
    public int adf_progr { get; set; }

    /// <summary>
    /// num progressivo id dell&apos;areaa download o ftp
    /// </summary>
    public int adf_prograr { get; set; }

    /// <summary>
    /// tipo di areaa a cui il file è associato D=area download;  F=ftp, ecc
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string adf_tipoarea { get; set; } = null!;

    /// <summary>
    /// nome del file fisico sul f.s.
    /// </summary>
    [StringLength(255)]
    public string adf_nomfile { get; set; } = null!;

    /// <summary>
    /// descrizione breve del contenuto del file
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string? adf_descr { get; set; }

    /// <summary>
    /// altre note estese relative al contenuto del file (opzionale)
    /// </summary>
    [Unicode(false)]
    public string? adf_note { get; set; }

    /// <summary>
    /// daat inzio / pubblciazione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime adf_datini { get; set; }

    /// <summary>
    /// data fine/scadenza
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime adf_datfin { get; set; }

    /// <summary>
    /// diemnsione (in k, in mb, ecc)
    /// </summary>
    [StringLength(15)]
    [Unicode(false)]
    public string? adf_dim { get; set; }
}
