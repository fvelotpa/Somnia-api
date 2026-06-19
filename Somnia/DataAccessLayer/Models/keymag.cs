using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

/// <summary>
/// Informazioni sul tipo movimento di magazzino
/// </summary>
[PrimaryKey("codditt", "km_codart", "km_magaz", "km_aammgg", "km_tipork", "km_serie", "km_numdoc", "km_riga", "km_anno", "km_commeca", "km_ubicaz")]
[Table("keymag")]
[Index("km_numdoc", "km_anno", "km_serie", "km_tipork", "km_riga", "codditt", Name = "keymag_keyott")]
public partial class keymag
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    /// Codice cliente/fornitore
    /// </summary>
    public int km_conto { get; set; }

    /// <summary>
    /// Codice Articolo
    /// </summary>
    [Key]
    [StringLength(50)]
    [Unicode(false)]
    public string km_codart { get; set; } = null!;

    /// <summary>
    /// Cod. Magazzino
    /// </summary>
    [Key]
    public short km_magaz { get; set; }

    /// <summary>
    /// Data documento
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime km_aammgg { get; set; }

    /// <summary>
    /// Tipo documento
    /// </summary>
    [Key]
    [StringLength(1)]
    [Unicode(false)]
    public string km_tipork { get; set; } = null!;

    /// <summary>
    /// Serie del n. documento
    /// </summary>
    [Key]
    [StringLength(3)]
    [Unicode(false)]
    public string km_serie { get; set; } = null!;

    /// <summary>
    /// Numero documento
    /// </summary>
    [Key]
    public int km_numdoc { get; set; }

    /// <summary>
    /// Num. riga documento
    /// </summary>
    [Key]
    public int km_riga { get; set; }

    /// <summary>
    /// Anno documento
    /// </summary>
    [Key]
    public short km_anno { get; set; }

    /// <summary>
    /// Commessa di produzione
    /// </summary>
    public int km_commen { get; set; }

    /// <summary>
    /// Commessa c.a. (compilata da movmag anche se articolo non gestito a commessa)
    /// </summary>
    [Key]
    public int km_commeca { get; set; }

    /// <summary>
    /// Sottocommessa di c.a.
    /// </summary>
    [StringLength(2)]
    [Unicode(false)]
    public string km_subcommeca { get; set; } = null!;

    /// <summary>
    /// Numero lotto
    /// </summary>
    public int km_lotto { get; set; }

    /// <summary>
    /// Carico/Scarico (+/-)
    /// </summary>
    public short km_carscar { get; set; }

    /// <summary>
    /// Causale di magazzino
    /// </summary>
    public short km_causale { get; set; }

    /// <summary>
    /// id. fase (pulito)
    /// </summary>
    public short km_fase { get; set; }

    /// <summary>
    /// ubic. dinamica (pulito)
    /// </summary>
    [Key]
    [StringLength(18)]
    [Unicode(false)]
    public string km_ubicaz { get; set; } = null!;

    /// <summary>
    /// Commessa c.a. (compilata da movmag solo se articolo gestito a commessa a ord/imp/magaz)
    /// </summary>
    public int km_commecap { get; set; }

    /// <summary>
    /// Numero lotto (usato per aggiornamento progressivi)
    /// </summary>
    public int km_lottop { get; set; }

    /// <summary>
    /// 1 sulla riga con km_magaz = mm_magaz, 2 dove km_magaz = mm_magaz2
    /// </summary>
    public int km_rigaid { get; set; }

    [ForeignKey("km_causale")]
    [InverseProperty("keymags")]
    public virtual tabcaum km_causaleNavigation { get; set; } = null!;

    [ForeignKey("km_numdoc, km_anno, km_serie, km_tipork, km_riga, codditt")]
    [InverseProperty("keymags")]
    public virtual movmag movmag { get; set; } = null!;

    [ForeignKey("km_magaz, codditt")]
    [InverseProperty("keymags")]
    public virtual tabmaga tabmaga { get; set; } = null!;
}
