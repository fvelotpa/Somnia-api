using System;
using System.Collections.Generic;
using System.ComponentModel.DataAnnotations;
using System.ComponentModel.DataAnnotations.Schema;
using Microsoft.EntityFrameworkCore;

namespace DataAccessLayer.Models;

[PrimaryKey("instid", "me_codcesp", "me_datreg", "me_riga", "codditt")]
[Table("TTMOVCESP")]
public partial class TTMOVCESP
{
    [Key]
    [StringLength(12)]
    [Unicode(false)]
    public string codditt { get; set; } = null!;

    [Key]
    public int instid { get; set; }

    /// <summary>
    /// Cod. cespite
    /// </summary>
    [Key]
    public int me_codcesp { get; set; }

    /// <summary>
    /// Data registrazione del movimento
    /// </summary>
    [Key]
    [Column(TypeName = "datetime")]
    public DateTime me_datreg { get; set; }

    /// <summary>
    /// Riga
    /// </summary>
    [Key]
    public int me_riga { get; set; }

    /// <summary>
    /// Cod. caus. mov. cespite
    /// </summary>
    public short? me_codcamc { get; set; }

    /// <summary>
    /// Descr. supplementare
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? me_descr { get; set; }

    /// <summary>
    /// Tipo ammort. applicato (1=norm.,2=antic.,3=acc.,4=ridotto) fiscale
    /// </summary>
    public short me_tipoamm { get; set; }

    /// <summary>
    /// Tipo ammort. applicato (1=norm.,2=antic.,3=acc.,4=ridotto) civil.
    /// </summary>
    public short me_civtipoamm { get; set; }

    /// <summary>
    /// Aliq. di ammortamento applicata (fiscale)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal me_aliq { get; set; }

    /// <summary>
    /// Aliq. amm. anticipato (fiscale)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal me_aliqant { get; set; }

    /// <summary>
    /// Aliq. di ammortamento applicata (civil.)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal me_civaliq { get; set; }

    /// <summary>
    /// Aliq. amm. anticipato (civil.)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal me_civaliqant { get; set; }

    /// <summary>
    /// Cod. cliente/fornitore
    /// </summary>
    public int me_conto { get; set; }

    /// <summary>
    /// N. documento
    /// </summary>
    public int me_numdoc { get; set; }

    /// <summary>
    /// serie documento
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string me_alfdoc { get; set; } = null!;

    /// <summary>
    /// Anno documento
    /// </summary>
    public short me_anndoc { get; set; }

    /// <summary>
    /// Data documento
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime? me_datdoc { get; set; }

    /// <summary>
    /// Num. protocollo
    /// </summary>
    public int me_numpro { get; set; }

    /// <summary>
    /// Incremento/decr. valore cespite (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_valore { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. normale (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_foamm { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. anticipato (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_foamant { get; set; }

    /// <summary>
    /// Importo amm. deducibile (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_ammded { get; set; }

    /// <summary>
    /// Importo amm. indeducibile (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_amnoded { get; set; }

    /// <summary>
    /// Importo amm. indeducibile in fututo (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_amnodedf { get; set; }

    /// <summary>
    /// Incremento plusvalenze (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_plusval { get; set; }

    /// <summary>
    /// Incremento minusvalenze (fiscale.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_minusval { get; set; }

    /// <summary>
    /// Valore di cessione (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_valvend { get; set; }

    /// <summary>
    /// Incremento plusvalenze non tass. (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_plusvaltas { get; set; }

    /// <summary>
    /// Incremento/decr. valore cespite (civil.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civvalore { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. normale (civil.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civfoamm { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. anticipato (civil.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civfoamant { get; set; }

    /// <summary>
    /// Incremento plusvalenze (civil.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civplusval { get; set; }

    /// <summary>
    /// Incremento minusvalenze (civil.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civminusval { get; set; }

    /// <summary>
    /// Valore di cessione (civil.)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civvalvend { get; set; }

    /// <summary>
    /// descr. causale (unbound)
    /// </summary>
    [StringLength(40)]
    [Unicode(false)]
    public string? me_descamc { get; set; }

    /// <summary>
    /// desc. di anagra
    /// </summary>
    [StringLength(50)]
    [Unicode(false)]
    public string? me_descr1 { get; set; }

    /// <summary>
    /// quantità (per acqisto, vendita, ecc.)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal me_quant { get; set; }

    /// <summary>
    /// Incremento minusvalenze non deducibili (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_minusnoded { get; set; }

    /// <summary>
    /// Aliq. di ammortamento normale applicabile (fiscale)
    /// </summary>
    [Column(TypeName = "decimal(27, 9)")]
    public decimal me_aliqnorm { get; set; }

    /// <summary>
    /// valore iva (dato aggiuntivo per valutazioni fiscali)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_iva { get; set; }

    /// <summary>
    /// Tipo movimento : C=civilistico, F=fiscale, E=civilistico e fiscale
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string me_tipmovfc { get; set; } = null!;

    /// <summary>
    /// data reg. p.nota
    /// </summary>
    [Column(TypeName = "datetime")]
    public DateTime me_datregpn { get; set; }

    /// <summary>
    /// n. reg. p.nota
    /// </summary>
    public int me_numregpn { get; set; }

    /// <summary>
    /// n. riga registrazione
    /// </summary>
    public int me_rigaregpn { get; set; }

    /// <summary>
    /// alfa protocollo
    /// </summary>
    [StringLength(3)]
    [Unicode(false)]
    public string me_alfprot { get; set; } = null!;

    /// <summary>
    /// Valore (costo storico) cespite ceduto (solo per cessioni parziali)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_valcesced { get; set; }

    /// <summary>
    /// movimento provvisorio
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string me_pnint { get; set; } = null!;

    /// <summary>
    /// Importo amm. anticipato indeducibile (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_amannoded { get; set; }

    /// <summary>
    /// se trattasi di amm. ridotto, è inferiore al minimo ? S/N
    /// </summary>
    [StringLength(1)]
    [Unicode(false)]
    public string me_ridinfmin { get; set; } = null!;

    /// <summary>
    /// Increm./decr. fondo amm. accell. (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_foamac { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm.inf al minimo (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_foamim { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. mannaia (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_foamma { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. spesabile (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_foamspe { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. non deducibile accellerato (fiscale)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_amacnoded { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. accell. (civ)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civfoamac { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm.inf al minimo (civ)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civfoamim { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. mannaia (civ)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civfoamma { get; set; }

    /// <summary>
    /// Increm./decr. fondo amm. spesabile (civ)
    /// </summary>
    [Column(TypeName = "money")]
    public decimal me_civfoamspe { get; set; }
}
