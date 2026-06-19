using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("codditt", "ivl_anno", "ivl_serie", "ivl_idproj", "ivl_vers", "ivl_id")]
[Table("imlivelli")]
[Index("codditt", "ivl_anno", "ivl_serie", "ivl_idproj", "ivl_vers", "ivl_livello", "ivl_padre", "ivl_ordin", Name = "IMLIVELLI_Key2")]
public partial class imlivelli
{
    /// <summary>
    /// Codice ditta
    /// </summary>
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Anno
    /// </summary>
    [Key]
    public short ivl_anno { get; set; }

    /// <summary>
    /// Serie
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string ivl_serie { get; set; } = null!;

    /// <summary>
    /// ID progetto
    /// </summary>
    [Key]
    public int ivl_idproj { get; set; }

    /// <summary>
    /// Versione
    /// </summary>
    [Key]
    public int ivl_vers { get; set; }

    /// <summary>
    /// Identificativo univoco del livello
    /// </summary>
    [Key]
    public int ivl_id { get; set; }

    /// <summary>
    /// Descrizione del livello
    /// </summary>
    [StringLength(255)]
    [Unicode(false)]
    public string ivl_descr { get; set; } = null!;

    /// <summary>
    /// Livello (1/2/3)
    /// </summary>
    public int ivl_livello { get; set; }

    /// <summary>
    /// Identificativo del padre del livello
    /// </summary>
    public int ivl_padre { get; set; }

    /// <summary>
    /// Ordinamento all&apos;interno del livello
    /// </summary>
    public int ivl_ordin { get; set; }

    /// <summary>
    /// Data/ora ultimo aggiornamento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime ivl_ultagg { get; set; }

    /// <summary>
    /// Nome operatore
    /// </summary>
    [StringLength(20)]
    [Unicode(false)]
    public string ivl_opnome { get; set; } = null!;

    /// <summary>
    /// N. commessa associata
    /// </summary>
    public int ivl_commeca { get; set; }
}
