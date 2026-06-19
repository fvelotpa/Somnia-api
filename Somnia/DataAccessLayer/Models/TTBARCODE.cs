using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "bc_code", "codditt")]
[Table("TTBARCODE")]
[Index("bc_codart", "bc_datins", "bc_code", Name = "TTBARCODE_i124_1")]
public partial class TTBARCODE
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    /// <summary>
    ///                              |EIALCF : sempre 0
    /// </summary>
    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Codice articolo      |EIALCF : per ora non usato; in futuro forse, cod. fiscale
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string bc_codart { get; set; } = null!;

    /// <summary>
    /// Data inserimento  |EIALCF : as_datini (data iniz. validita anasto)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? bc_datins { get; set; }

    /// <summary>
    /// Codice a barre     |EIALCF : A/V ,per acq/vend, seguito da numero progreesivo cli/forn (come bv_prezzoun di TTBUDVEN, ma formattato con 9 cifre:  &apos;000000000&apos; )
    /// </summary>
    [Key]
    [StringLength(255)]
    [Unicode(false)]
    public string bc_code { get; set; } = null!;

    /// <summary>
    /// Unita&apos; di misura/Confezione  |EIALCF : V / A  vendite o acquisti, come bv_codcfam di TTBUDVEN
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string? bc_unmis { get; set; }

    /// <summary>
    /// Quantita&apos; confezione |EIALCF : numero progreesivo cli/forn (come bv_prezzoun di TTBUDVEN, come valore numerico doppia prec. per le join)=
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal bc_quant { get; set; }

    /// <summary>
    /// Ora inserimento  |EIALCF : cod. conto cli/forn
    /// </summary>
    public int bc_orins { get; set; }

    /// <summary>
    /// Data ultimo aggiornam.  |EIALCF : as_dafin (data fine validita anasto)
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? bc_datagg { get; set; }

    /// <summary>
    /// Ora ultimo aggiornam.
    /// </summary>
    public int bc_oragg { get; set; }

    /// <summary>
    /// Tipo: E=ean13, C=Code39, 2=2su5 interleaved, 8=Ean8,I=ISBN, F=farmaceutico, A=AltroIndustr., U=UPC
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string bc_tipo { get; set; } = null!;

    /// <summary>
    /// taglia (TCO)
    /// </summary>
    [StringLength(5)]
    [Unicode(false)]
    public string? bc_tagl { get; set; }

    /// <summary>
    /// id. di fase (rel 13)
    /// </summary>
    public short bc_fase { get; set; }
}
