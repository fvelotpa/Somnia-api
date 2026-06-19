using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Tabella di definizione dei Modelli Base per pratiche CCIAA
/// </summary>
[Table("ccomodb")]
public partial class ccomodb
{
    /// <summary>
    /// Coordinata X cioè identificativo del modello
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string ccm_coordx { get; set; } = null!;

    /// <summary>
    /// Progressivo del modello (se = 0 non è un modello base)
    /// </summary>
    public short ccm_prog { get; set; }

    /// <summary>
    /// Nome del modello
    /// </summary>
    [StringLength(4)]
    [Unicode(false)]
    public string? ccm_nome { get; set; }

    /// <summary>
    /// Descrizione del modello
    /// </summary>
    [StringLength(64)]
    [Unicode(false)]
    public string? ccm_desc { get; set; }

    /// <summary>
    /// Sequenza all&apos;interno del file telematico
    /// </summary>
    public short ccm_seq { get; set; }

    /// <summary>
    /// Allegati ammessi
    /// </summary>
    [StringLength(32)]
    [Unicode(false)]
    public string? ccm_alamm { get; set; }

    /// <summary>
    /// Numerosità (-1 modello non previsto; 0 = quanti ne servono; 1 = modello unico)
    /// </summary>
    public short ccm_num { get; set; }
}
