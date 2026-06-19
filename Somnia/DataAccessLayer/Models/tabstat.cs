using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Stati esteri
/// </summary>
[Table("tabstat")]
public partial class tabstat
{
    /// <summary>
    /// Sigla stato (automobil./postale/interno)
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string tb_codstat { get; set; } = null!;

    /// <summary>
    /// Nome Stato
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tb_desstat { get; set; }

    /// <summary>
    /// Sigla Iso (solo per i paesi UE)
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_siglacee { get; set; }

    /// <summary>
    /// Cod. stato estero per 770
    /// </summary>
    public short tb_cod770 { get; set; }

    /// <summary>
    /// Cod. valuta dello stato
    /// </summary>
    public short tb_codvstat { get; set; }

    /// <summary>
    /// Stato della UE (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ue { get; set; } = null!;

    /// <summary>
    /// Sigla Iso  per tutti gli stati
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_siglaiso { get; set; }

    /// <summary>
    /// Cod. alfan. per controllo cod. fiscale
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? tb_codpercf { get; set; }

    /// <summary>
    /// cod. nazionalità
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_codnaz { get; set; }

    /// <summary>
    /// Soppresso (S/N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_soppresso { get; set; } = null!;

    /// <summary>
    /// data istituzione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datini { get; set; }

    /// <summary>
    /// data soppressione
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_datfin { get; set; }

    /// <summary>
    /// E&apos; uno stato (S) oppure un territorio (N)
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_isstato { get; set; } = null!;

    /// <summary>
    /// Descrizione ISO stato estero
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? tb_descriso { get; set; }

    /// <summary>
    /// Codice ISO alfa 3
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? tb_codisoa3 { get; set; }
}
