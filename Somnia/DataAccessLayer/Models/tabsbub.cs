using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "tb_codsbub")]
[Table("tabsbub")]
public partial class tabsbub
{
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Progressivo
    /// </summary>
    [Key]
    public int tb_codsbub { get; set; }

    /// <summary>
    /// Richiesta elevazione windows
    /// </summary>
    [StringLength(100)]
    [Unicode(false)]
    public string tb_dessbub { get; set; } = null!;

    /// <summary>
    /// Codice Configurazione Batch
    /// </summary>
    public int tb_codcbub { get; set; }

    /// <summary>
    /// Tipo attivazione
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_tipoattiv { get; set; } = null!;

    /// <summary>
    /// Cadenza
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_cadenza { get; set; } = null!;

    /// <summary>
    /// Data\ora inizio
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? tb_dtorinizio { get; set; }

    /// <summary>
    /// Ricorrenza
    /// </summary>
    public short tb_ricorrenza { get; set; }

    /// <summary>
    /// Lunedì
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_lun { get; set; } = null!;

    /// <summary>
    /// Martedì
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_mart { get; set; } = null!;

    /// <summary>
    /// Mercoledì
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_merc { get; set; } = null!;

    /// <summary>
    /// Giovedì
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_giov { get; set; } = null!;

    /// <summary>
    /// Venerdì
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_ven { get; set; } = null!;

    /// <summary>
    /// Sabato
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_sab { get; set; } = null!;

    /// <summary>
    /// Domenica
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_dom { get; set; } = null!;

    /// <summary>
    /// Ripeti l&apos;attività (in minuti)
    /// </summary>
    public short tb_ripeti { get; set; }

    /// <summary>
    /// Arresta l&apos;attività se non termina entro i minuti indicati
    /// </summary>
    public short tb_arresta { get; set; }

    /// <summary>
    /// Tipo di accesso windows
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_accessowin { get; set; } = null!;

    /// <summary>
    /// Richiesta elevazione windows
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string tb_elevawin { get; set; } = null!;
}
